using PharmacySystem.Application.DTOs;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Application.Services;

public class DrugService : IDrugService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDrugAIService _aiService;

    public DrugService(IUnitOfWork unitOfWork, IDrugAIService aiService)
    {
        _unitOfWork = unitOfWork;
        _aiService = aiService;
    }

    public async Task<IEnumerable<DrugDto>> GetAllDrugsAsync()
    {
        var drugs = await _unitOfWork.Drugs.GetAllAsync();
        var drugDtos = new List<DrugDto>();
        foreach (var drug in drugs)
        {
            drugDtos.Add(await MapToDtoAsync(drug));
        }
        return drugDtos;
    }

    public async Task<DrugDto?> GetDrugByIdAsync(int id)
    {
        var drug = await _unitOfWork.Drugs.GetByIdAsync(id);
        return drug != null ? await MapToDtoAsync(drug) : null;
    }

    public async Task<IEnumerable<DrugDto>> SearchDrugsAsync(string query)
    {
        var results = await _unitOfWork.Drugs.SearchDrugsAsync(query);
        var drugDtos = new List<DrugDto>();
        foreach (var drug in results)
        {
            drugDtos.Add(await MapToDtoAsync(drug));
        }
        return drugDtos;
    }

    public async Task<bool> AddToInventoryAsync(int pharmacyId, int drugId, int quantity, decimal price, DateTime expiry)
    {
        var drug = await _unitOfWork.Drugs.GetByIdAsync(drugId);
        if (drug == null) return false;

        // AI Verification
        var ingredients = drug.DrugIngredients.Select(i => i.IngredientNameAr).ToList();
        if (await _aiService.IsDrugForbiddenAsync(null, drug.TradeNameAr, null, drug.ScientificNameAr, ingredients))
        {
            return false;
        }

        var inventory = new PharmacyInventory
        {
            PharmacyId = pharmacyId,
            DrugId = drugId,
            Quantity = quantity,
            SellingPrice = price,
            ExpirationDate = expiry,
            Status = quantity <= 0 ? StockStatus.OutOfStock : StockStatus.InStock
        };

        await _unitOfWork.Inventories.AddAsync(inventory);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    private async Task<DrugDto> MapToDtoAsync(Drug d)
    {
        var ingredients = d.DrugIngredients.Select(i => i.IngredientNameAr).ToList();
        var isForbidden = await _aiService.IsDrugForbiddenAsync(null, d.TradeNameAr, null, d.ScientificNameAr, ingredients);
        
        d.IsForbidden = isForbidden; // Set on entity for consistency
        
        return new DrugDto
        {
            Id = d.Id,
            TradeNameAr = d.TradeNameAr,
            ScientificNameAr = d.ScientificNameAr,
            DescriptionAr = d.DescriptionAr,
            CategoryNameAr = d.Category?.CategoryNameAr ?? "عام",
            ManufacturerNameAr = d.Manufacturer?.NameAr ?? "غير معروف",
            IsForbidden = isForbidden,
            Price = d.Inventories?.Any() == true ? d.Inventories.Min(i => i.SellingPrice) : 0,
            Ingredients = ingredients,
            ExpirationDate = d.ExpirationDate,
            IsActive = d.IsActive,
            BatchNumber = d.BatchNumber,
            RegistrationNumber = d.RegistrationNumber,
            ProductionDate = d.ProductionDate
        };
    }
}



using PharmacySystem.Application.DTOs;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Application.Services;

public class PharmacyService : IPharmacyService
{
    private readonly IUnitOfWork _unitOfWork;

    public PharmacyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<PharmacyDto>> GetAllPharmaciesAsync()
    {
        var pharmacies = await _unitOfWork.Pharmacies.GetAllAsync();
        var subscriptions = await _unitOfWork.Subscriptions.GetAllAsync();
        
        // Filter to only active and not expired subscriptions
        var activePharmacyIds = subscriptions
            .Where(s => s.SubscriberType == "Pharmacy" && s.Status == "Active" && s.EndDate > DateTime.Now)
            .Select(s => s.PharmacyId)
            .Distinct()
            .ToList();

        return pharmacies
            .Where(p => activePharmacyIds.Contains(p.Id))
            .Select(p => new PharmacyDto
            {
                Id = p.Id,
                PharmacyNameAr = p.PharmacyNameAr,
                CityAr = p.CityAr,
                District = p.District,
                Status = p.Status,
                InventoryCount = p.Inventories.Count,
                Logo = p.Logo
            });
    }

    public async Task<PharmacyDto?> GetPharmacyByIdAsync(int id)
    {
        var p = await _unitOfWork.Pharmacies.GetByIdAsync(id);
        if (p == null) return null;
        return new PharmacyDto
        {
            Id = p.Id,
            PharmacyNameAr = p.PharmacyNameAr,
            CityAr = p.CityAr,
            District = p.District,
            Status = p.Status,
            InventoryCount = p.Inventories.Count,
            Logo = p.Logo
        };
    }

    public async Task CreatePharmacyAsync(PharmacyDto dto)
    {
        var pharmacy = new Pharmacy
        {
            PharmacyNameAr = dto.PharmacyNameAr,
            CityAr = dto.CityAr,
            Status = dto.Status
        };
        await _unitOfWork.Pharmacies.AddAsync(pharmacy);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdatePharmacyAsync(PharmacyDto dto)
    {
        var pharmacy = await _unitOfWork.Pharmacies.GetByIdAsync(dto.Id);
        if (pharmacy != null)
        {
            pharmacy.PharmacyNameAr = dto.PharmacyNameAr;
            pharmacy.CityAr = dto.CityAr;
            pharmacy.Status = dto.Status;
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task DeletePharmacyAsync(int id)
    {
        var pharmacy = await _unitOfWork.Pharmacies.GetByIdAsync(id);
        if (pharmacy != null)
        {
            // Note: Currently using context directly if generic repo doesn't expose delete 
            // In our UnitOfWork, Pharmacies is PharmacyRepository which will be updated.
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task TogglePharmacyStatusAsync(int id, bool isActive)
    {
        var pharmacy = await _unitOfWork.Pharmacies.GetByIdAsync(id);
        if (pharmacy != null)
        {
            pharmacy.IsActive = isActive;
            pharmacy.Status = isActive ? "Active" : "Inactive";
            _unitOfWork.Pharmacies.Update(pharmacy);
            await _unitOfWork.CompleteAsync();
        }
    }
}


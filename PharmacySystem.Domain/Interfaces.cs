using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Domain.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<T?> GetByIdAsync(string id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public interface ICompanyRepository : IGenericRepository<Company> { }
public interface IPharmacyRepository : IGenericRepository<Pharmacy> { }

public interface IDrugRepository : IGenericRepository<Drug>
{
    Task<IEnumerable<Drug>> SearchDrugsAsync(string query);
    Task<Drug?> GetDrugWithAlternativesAsync(int id);
    Task<IEnumerable<Drug>> GetDrugsByCompanyIdAsync(int companyId);
    Task<IEnumerable<Drug>> GetDrugsByPharmacyIdAsync(int pharmacyId);
    Task<IEnumerable<Drug>> GetAllWithDetailsAsync();
    Task<Drug?> GetByIdWithDetailsAsync(int id);
}

public interface IInventoryRepository : IGenericRepository<PharmacyInventory>
{
    Task<IEnumerable<PharmacyInventory>> GetByPharmacyIdAsync(int pharmacyId);
    Task UpdateQuantityAsync(int inventoryId, int newQuantity);
    Task<IEnumerable<PharmacyInventory>> GetExpiringSoonAsync(int days);
}

public interface IDrugAIService
{
    Task<bool> IsDrugForbiddenAsync(string? tradeName, string? tradeNameAr, string? scientificName, string? scientificNameAr, List<string>? ingredients = null);
    Task<IEnumerable<ForbiddenIngredient>> GetForbiddenIngredientsAsync();
}
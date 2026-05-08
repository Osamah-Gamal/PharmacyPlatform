using Microsoft.EntityFrameworkCore;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Infrastructure.Data;
using PharmacySystem.Domain.Enums;

namespace PharmacySystem.Infrastructure.Repositories;

public class InventoryRepository : GenericRepository<PharmacyInventory>, IInventoryRepository
{
    private readonly PharmacyDbContext _context;

    public InventoryRepository(PharmacyDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PharmacyInventory>> GetByPharmacyIdAsync(int pharmacyId)
    {
        return await _dbSet
            .Include(i => i.Drug)
            .Where(i => i.PharmacyId == pharmacyId)
            .ToListAsync();
    }

    public async Task UpdateQuantityAsync(int inventoryId, int newQuantity)
    {
        var item = await GetByIdAsync(inventoryId);
        if (item != null)
        {
            item.Quantity = newQuantity;
            item.Status = newQuantity <= 0 ? StockStatus.OutOfStock : 
                          newQuantity <= item.ReorderLevel ? StockStatus.LowStock : 
                          StockStatus.InStock;
            _context.Update(item);
        }
    }

    public async Task<IEnumerable<PharmacyInventory>> GetExpiringSoonAsync(int days)
    {
        var cutoff = DateTime.Now.AddDays(days);
        return await _dbSet
            .Include(i => i.Drug)
            .Where(i => i.ExpirationDate <= cutoff)
            .ToListAsync();
    }
}

using Microsoft.EntityFrameworkCore;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Infrastructure.Data;

namespace PharmacySystem.Infrastructure.Repositories;

public class DrugRepository : GenericRepository<Drug>, IDrugRepository
{
    private readonly PharmacyDbContext _context;

    public DrugRepository(PharmacyDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Drug>> SearchDrugsAsync(string searchTerm)
    {
        return await _context.Drugs
            .Where(d => d.TradeNameAr.Contains(searchTerm) ||
                        (d.ScientificNameAr != null && d.ScientificNameAr.Contains(searchTerm)))
            .Include(d => d.Category)
            .Include(d => d.Manufacturer)
            .ToListAsync();
    }

    public async Task<IEnumerable<Drug>> GetDrugsByCompanyIdAsync(int companyId)
    {
        return await _context.Drugs
            .Where(d => d.CompanyId == companyId)
            .Include(d => d.Category)
            .Include(d => d.Manufacturer)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Drug>> GetDrugsByPharmacyIdAsync(int pharmacyId)
    {
        return await _context.Drugs
            .Where(d => d.PharmacyId == pharmacyId)
            .Include(d => d.Category)
            .Include(d => d.Manufacturer)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
    }

    public async Task<Drug?> GetDrugWithAlternativesAsync(int drugId)
    {
        return await _context.Drugs
            .Include(d => d.Alternatives)
                .ThenInclude(a => a.AlternativeDrug)
            .FirstOrDefaultAsync(d => d.Id == drugId);
    }

    public async Task<IEnumerable<Drug>> GetAllWithDetailsAsync()
    {
        return await _context.Drugs
            .Include(d => d.Category)
            .Include(d => d.Manufacturer)
            .Include(d => d.Pharmacy)
            .Include(d => d.Company)
            .ToListAsync();
    }

    public async Task<Drug?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Drugs
            .Include(d => d.Category)
            .Include(d => d.Manufacturer)
            .Include(d => d.Pharmacy)
            .Include(d => d.Company)
            .Include(d => d.Alternatives)
                .ThenInclude(a => a.AlternativeDrug)
            .FirstOrDefaultAsync(d => d.Id == id);
    }
}
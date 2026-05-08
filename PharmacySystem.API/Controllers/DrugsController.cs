using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystem.Infrastructure.Data;

namespace PharmacySystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DrugsController : ControllerBase
{
    private readonly PharmacyDbContext _context;

    public DrugsController(PharmacyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetDrugs()
    {
        var drugs = await _context.Drugs
            .Include(d => d.Manufacturer)
            .Include(d => d.Category)
            .Select(d => new {
                d.Id,
                Name = d.TradeNameAr,
                Category = d.Category != null ? d.Category.CategoryNameAr : "N/A",
                ManufacturerName = d.Manufacturer != null ? d.Manufacturer.NameAr : "N/A",
                d.IsForbidden
            })
            .ToListAsync();
        return Ok(drugs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDrug(int id)
    {
        var drug = await _context.Drugs
            .Include(d => d.Manufacturer)
            .Include(d => d.Category)
            .Include(d => d.DrugIngredients)
            .FirstOrDefaultAsync(d => d.Id == id);
            
        if (drug == null) return NotFound();
        return Ok(drug);
    }
}

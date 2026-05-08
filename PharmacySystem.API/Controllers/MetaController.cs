using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Infrastructure.Data;

namespace PharmacySystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly PharmacyDbContext _context;

    public CompaniesController(PharmacyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Company>>> GetCompanies()
    {
        return Ok(await _context.Companies.ToListAsync());
    }
}

[ApiController]
[Route("api/[controller]")]
public class PharmaciesController : ControllerBase
{
    private readonly PharmacyDbContext _context;

    public PharmaciesController(PharmacyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pharmacy>>> GetPharmacies()
    {
        return Ok(await _context.Pharmacies.ToListAsync());
    }
}

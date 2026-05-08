using PharmacySystem.Application.DTOs;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _unitOfWork;

    public CompanyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
    {
        var companies = await _unitOfWork.Companies.GetAllAsync();
        var subscriptions = await _unitOfWork.Subscriptions.GetAllAsync();

        // Filter to only active and not expired subscriptions
        var activeCompanyIds = subscriptions
            .Where(s => s.SubscriberType == "Company" && s.Status == "Active" && s.EndDate > DateTime.Now)
            .Select(s => s.CompanyId)
            .Distinct()
            .ToList();

        return companies
            .Where(c => activeCompanyIds.Contains(c.Id))
            .Select(c => new CompanyDto
            {
                Id = c.Id,
                CompanyNameAr = c.CompanyNameAr,
                CountryAr = c.CountryAr,
                Status = c.Status,
                DrugsCount = c.Drugs.Count,
                Logo = c.Logo
            });
    }

    public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
    {
        var c = await _unitOfWork.Companies.GetByIdAsync(id);
        if (c == null) return null;
        return new CompanyDto
        {
            Id = c.Id,
            CompanyNameAr = c.CompanyNameAr,
            CountryAr = c.CountryAr,
            Status = c.Status,
            DrugsCount = c.Drugs.Count,
            Logo = c.Logo
        };
    }

    public async Task CreateCompanyAsync(CompanyDto dto)
    {
        var company = new Company
        {
            CompanyNameAr = dto.CompanyNameAr,
            CountryAr = dto.CountryAr,
            Status = dto.Status
        };
        await _unitOfWork.Companies.AddAsync(company);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateCompanyAsync(CompanyDto dto)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(dto.Id);
        if (company != null)
        {
            company.CompanyNameAr = dto.CompanyNameAr;
            company.CountryAr = dto.CountryAr;
            company.Status = dto.Status;
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task DeleteCompanyAsync(int id)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id);
        if (company != null)
        {
            _unitOfWork.Companies.Delete(company);
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task ToggleCompanyStatusAsync(int id, bool isActive)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id);
        if (company != null)
        {
            company.IsActive = isActive;
            company.Status = isActive ? "Active" : "Inactive";
            _unitOfWork.Companies.Update(company);
            await _unitOfWork.CompleteAsync();
        }
    }
}


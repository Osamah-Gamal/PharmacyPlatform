using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Infrastructure.Data;
using PharmacySystem.Infrastructure.Repositories;

namespace PharmacySystem.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly PharmacyDbContext _context;
    private IDbContextTransaction? _currentTransaction;

    public UnitOfWork(PharmacyDbContext context)
    {
        _context = context;
        Companies = new GenericRepository<Company>(_context);
        CompanyProfiles = new GenericRepository<CompanyProfile>(_context);
        Pharmacies = new GenericRepository<Pharmacy>(_context);
        PharmacyProfiles = new GenericRepository<PharmacyProfile>(_context);
        Manufacturers = new GenericRepository<Manufacturer>(_context);
        
        HostingRequests = new GenericRepository<HostingRequest>(_context);
        SubscriptionPlans = new GenericRepository<SubscriptionPlan>(_context);
        Subscriptions = new GenericRepository<Subscription>(_context);
        Payments = new GenericRepository<Payment>(_context);
        Invoices = new GenericRepository<Invoice>(_context);
        SubscriptionRenewalRequests = new GenericRepository<SubscriptionRenewalRequest>(_context);
        
        Drugs = new DrugRepository(_context);
        DrugCategories = new GenericRepository<DrugCategory>(_context);
        DrugIngredients = new GenericRepository<DrugIngredient>(_context);
        DrugAlternatives = new GenericRepository<DrugAlternative>(_context);
        ForbiddenIngredients = new GenericRepository<ForbiddenIngredient>(_context);
        DrugInteractions = new GenericRepository<DrugInteraction>(_context);
        ProhibitedDrugs = new GenericRepository<ProhibitedDrug>(_context);
        
        Inventories = new InventoryRepository(_context);
        InventoryTransactions = new GenericRepository<InventoryTransaction>(_context);
        
        Prescriptions = new GenericRepository<Prescription>(_context);
        PrescriptionItems = new GenericRepository<PrescriptionItem>(_context);
        
        UserProfiles = new GenericRepository<UserProfile>(_context);
        UserAddresses = new GenericRepository<UserAddress>(_context);
        Notifications = new GenericRepository<Notification>(_context);
        NotificationTemplates = new GenericRepository<NotificationTemplate>(_context);
        ChatMessages = new GenericRepository<ChatMessage>(_context);
        
        AuditLogs = new GenericRepository<AuditLog>(_context);
        ActivityLogs = new GenericRepository<ActivityLog>(_context);
        SystemConfigurations = new GenericRepository<SystemConfiguration>(_context);
        SystemSettings = new GenericRepository<SystemSettings>(_context);
        ProhibitedDrugLogs = new GenericRepository<ProhibitedDrugLog>(_context);
        Reports = new GenericRepository<Report>(_context);
        ScheduledReports = new GenericRepository<ScheduledReport>(_context);
        DrugPriceHistory = new GenericRepository<DrugPriceHistory>(_context);
        Feedbacks = new GenericRepository<Feedback>(_context);
        UserFavorites = new GenericRepository<UserFavorite>(_context);
        UserRatings = new GenericRepository<UserRating>(_context);
        Currencies = new GenericRepository<Currency>(_context);
    }

    public IGenericRepository<Company> Companies { get; }
    public IGenericRepository<CompanyProfile> CompanyProfiles { get; }
    public IGenericRepository<Pharmacy> Pharmacies { get; }
    public IGenericRepository<PharmacyProfile> PharmacyProfiles { get; }
    public IGenericRepository<Manufacturer> Manufacturers { get; }
    public IGenericRepository<HostingRequest> HostingRequests { get; }
    public IGenericRepository<SubscriptionPlan> SubscriptionPlans { get; }
    public IGenericRepository<Subscription> Subscriptions { get; }
    public IGenericRepository<Payment> Payments { get; }
    public IGenericRepository<Invoice> Invoices { get; }
    public IGenericRepository<SubscriptionRenewalRequest> SubscriptionRenewalRequests { get; }
    public IDrugRepository Drugs { get; }
    public IGenericRepository<DrugCategory> DrugCategories { get; }
    public IGenericRepository<DrugIngredient> DrugIngredients { get; }
    public IGenericRepository<DrugAlternative> DrugAlternatives { get; }
    public IGenericRepository<ForbiddenIngredient> ForbiddenIngredients { get; }
    public IGenericRepository<DrugInteraction> DrugInteractions { get; }
    public IGenericRepository<ProhibitedDrug> ProhibitedDrugs { get; }
    public IInventoryRepository Inventories { get; }
    public IGenericRepository<InventoryTransaction> InventoryTransactions { get; }
    public IGenericRepository<Prescription> Prescriptions { get; }
    public IGenericRepository<PrescriptionItem> PrescriptionItems { get; }
    public IGenericRepository<UserProfile> UserProfiles { get; }
    public IGenericRepository<UserAddress> UserAddresses { get; }
    public IGenericRepository<Notification> Notifications { get; }
    public IGenericRepository<NotificationTemplate> NotificationTemplates { get; }
    public IGenericRepository<ChatMessage> ChatMessages { get; }
    public IGenericRepository<AuditLog> AuditLogs { get; }
    public IGenericRepository<ActivityLog> ActivityLogs { get; }
    public IGenericRepository<SystemConfiguration> SystemConfigurations { get; }
    public IGenericRepository<SystemSettings> SystemSettings { get; }
    public IGenericRepository<ProhibitedDrugLog> ProhibitedDrugLogs { get; }
    public IGenericRepository<Report> Reports { get; }
    public IGenericRepository<ScheduledReport> ScheduledReports { get; }
    public IGenericRepository<DrugPriceHistory> DrugPriceHistory { get; }
    public IGenericRepository<Feedback> Feedbacks { get; }
    public IGenericRepository<UserFavorite> UserFavorites { get; }
    public IGenericRepository<UserRating> UserRatings { get; }
    public IGenericRepository<Currency> Currencies { get; }

    public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();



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

    public async Task<CompanyProfile> GetCompanyProfileByCompanyIdAsync(int companyId)
    {
        return await _context.CompanyProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId);
    }

    public async Task<PharmacyProfile> GetPharmacyProfileByPharmacyIdAsync(int pharmacyId)
    {
        return await _context.PharmacyProfiles
            .FirstOrDefaultAsync(p => p.PharmacyId == pharmacyId);
    }

    public async Task<IEnumerable<Subscription>> GetSubscriptionsByCompanyIdAsync(int companyId)
    {
        return await _context.Subscriptions
            .Where(s => s.CompanyId == companyId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }



}

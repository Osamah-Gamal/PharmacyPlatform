using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Company> Companies { get; }
    IGenericRepository<CompanyProfile> CompanyProfiles { get; }
    IGenericRepository<Pharmacy> Pharmacies { get; }
    IGenericRepository<PharmacyProfile> PharmacyProfiles { get; }
    IGenericRepository<Manufacturer> Manufacturers { get; }
    
    IGenericRepository<HostingRequest> HostingRequests { get; }
    IGenericRepository<SubscriptionPlan> SubscriptionPlans { get; }
    IGenericRepository<Subscription> Subscriptions { get; }
    IGenericRepository<Payment> Payments { get; }
    IGenericRepository<Invoice> Invoices { get; }
    IGenericRepository<SubscriptionRenewalRequest> SubscriptionRenewalRequests { get; }
    
    IDrugRepository Drugs { get; }
    IGenericRepository<DrugCategory> DrugCategories { get; }
    IGenericRepository<DrugIngredient> DrugIngredients { get; }
    IGenericRepository<DrugAlternative> DrugAlternatives { get; }
    IGenericRepository<ForbiddenIngredient> ForbiddenIngredients { get; }
    IGenericRepository<DrugInteraction> DrugInteractions { get; }
    IGenericRepository<ProhibitedDrug> ProhibitedDrugs { get; }
    
    IInventoryRepository Inventories { get; }
    IGenericRepository<InventoryTransaction> InventoryTransactions { get; }
    
    IGenericRepository<Prescription> Prescriptions { get; }
    IGenericRepository<PrescriptionItem> PrescriptionItems { get; }
    
    IGenericRepository<UserProfile> UserProfiles { get; }
    IGenericRepository<UserAddress> UserAddresses { get; }
    IGenericRepository<Notification> Notifications { get; }
    IGenericRepository<NotificationTemplate> NotificationTemplates { get; }
    IGenericRepository<ChatMessage> ChatMessages { get; }
    
    IGenericRepository<AuditLog> AuditLogs { get; }
    IGenericRepository<ActivityLog> ActivityLogs { get; }
    IGenericRepository<SystemConfiguration> SystemConfigurations { get; }
    IGenericRepository<SystemSettings> SystemSettings { get; }
    IGenericRepository<ProhibitedDrugLog> ProhibitedDrugLogs { get; }
    IGenericRepository<Report> Reports { get; }
    IGenericRepository<ScheduledReport> ScheduledReports { get; }
    IGenericRepository<DrugPriceHistory> DrugPriceHistory { get; }
    IGenericRepository<Feedback> Feedbacks { get; }
    IGenericRepository<Currency> Currencies { get; }


    //
    IGenericRepository<UserFavorite> UserFavorites { get; }
    IGenericRepository<UserRating> UserRatings { get; }

    Task<IEnumerable<Drug>> GetDrugsByCompanyIdAsync(int companyId);
    Task<IEnumerable<Drug>> GetDrugsByPharmacyIdAsync(int pharmacyId);
    Task<CompanyProfile> GetCompanyProfileByCompanyIdAsync(int companyId);
    Task<PharmacyProfile> GetPharmacyProfileByPharmacyIdAsync(int pharmacyId);
    Task<IEnumerable<Subscription>> GetSubscriptionsByCompanyIdAsync(int companyId);

    //
 

  
    Task<int> CompleteAsync();
}

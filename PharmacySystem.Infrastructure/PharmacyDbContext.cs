using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Infrastructure.Data;

public class PharmacyDbContext : IdentityDbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options) { }

    #region 1. Companies & Pharmacies
    public DbSet<Company> Companies { get; set; } = null!;
    public DbSet<CompanyProfile> CompanyProfiles { get; set; } = null!;
    public DbSet<Pharmacy> Pharmacies { get; set; } = null!;
    public DbSet<PharmacyProfile> PharmacyProfiles { get; set; } = null!;
    public DbSet<Manufacturer> Manufacturers { get; set; } = null!;
    #endregion

    #region 2. SaaS Module
    public DbSet<HostingRequest> HostingRequests { get; set; } = null!;
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; } = null!;
    public DbSet<Subscription> Subscriptions { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;
    public DbSet<Invoice> Invoices { get; set; } = null!;
    public DbSet<SubscriptionRenewalRequest> SubscriptionRenewalRequests { get; set; } = null!;
    #endregion

    #region 3. Clinical & Medical
    public DbSet<Drug> Drugs { get; set; } = null!;
    public DbSet<DrugCategory> DrugCategories { get; set; } = null!;
    public DbSet<DrugIngredient> DrugIngredients { get; set; } = null!;
    public DbSet<DrugAlternative> DrugAlternatives { get; set; } = null!;
    public DbSet<ForbiddenIngredient> ForbiddenIngredients { get; set; } = null!;
    public DbSet<DrugInteraction> DrugInteractions { get; set; } = null!;
    public DbSet<ProhibitedDrug> ProhibitedDrugs { get; set; } = null!;
    #endregion

    #region 4. Inventory & Transactions
    public DbSet<PharmacyInventory> Inventories { get; set; } = null!;
    public DbSet<InventoryTransaction> InventoryTransactions { get; set; } = null!;
    #endregion

    #region 5. Prescriptions
    public DbSet<Prescription> Prescriptions { get; set; } = null!;
    public DbSet<PrescriptionItem> PrescriptionItems { get; set; } = null!;
    #endregion

    #region 6. Users & Notifications
    public DbSet<UserProfile> UserProfiles { get; set; } = null!;
    public DbSet<UserAddress> UserAddresses { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<NotificationTemplate> NotificationTemplates { get; set; } = null!;
    public DbSet<ChatMessage> ChatMessages { get; set; } = null!;
    #endregion

    #region 7. Logs, Audit & Infrastructure
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;
    public DbSet<ActivityLog> ActivityLogs { get; set; } = null!;
    public DbSet<SystemConfiguration> SystemConfigurations { get; set; } = null!;
    public DbSet<Report> Reports { get; set; } = null!;
    public DbSet<SystemSettings> SystemSettings { get; set; } = null!;
    public DbSet<ProhibitedDrugLog> ProhibitedDrugLogs { get; set; } = null!;
    public DbSet<ScheduledReport> ScheduledReports { get; set; } = null!;
    public DbSet<DrugPriceHistory> DrugPriceHistory { get; set; } = null!;
    public DbSet<Feedback> Feedbacks { get; set; } = null!;
    public DbSet<Currency> Currencies { get; set; } = null!;
    #endregion

    #region 8. Interactive Features
    public DbSet<UserFavorite> UserFavorites { get; set; } = null!;
    public DbSet<UserRating> UserRatings { get; set; } = null!;
    #endregion

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Foreign Key Configurations
        builder.Entity<DrugAlternative>()
            .HasOne(da => da.Drug)
            .WithMany(d => d.Alternatives)
            .HasForeignKey(da => da.DrugId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DrugAlternative>()
            .HasOne(da => da.AlternativeDrug)
            .WithMany()
            .HasForeignKey(da => da.AlternativeDrugId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DrugInteraction>()
            .HasOne(di => di.Drug1)
            .WithMany()
            .HasForeignKey(di => di.DrugId1)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DrugInteraction>()
            .HasOne(di => di.Drug2)
            .WithMany()
            .HasForeignKey(di => di.DrugId2)
            .OnDelete(DeleteBehavior.Restrict);

        // Pharmacy Inventory Mapping
        builder.Entity<PharmacyInventory>()
            .Property(p => p.SellingPrice)
            .HasColumnType("decimal(18,2)");

        builder.Entity<PharmacyInventory>()
            .Property(p => p.DiscountPercentage)
            .HasColumnType("decimal(5,2)");

        // Notifications
        builder.Entity<Notification>()
            .HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(c => c.UserId);

        // Decimal Precision for Multi-layer Schema
        foreach (var property in builder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            if (property.GetColumnType() == null)
            {
                property.SetColumnType("decimal(18,2)");
            }
        }


        // SaaS Deletion Harmony (Manual Cascade Handling in Controllers)
        builder.Entity<Drug>()
            .HasOne(d => d.Company)
            .WithMany(c => c.Drugs)
            .HasForeignKey(d => d.CompanyId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Entity<Drug>()
            .HasOne(d => d.Pharmacy)
            .WithMany(p => p.Drugs)
            .HasForeignKey(d => d.PharmacyId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Entity<Subscription>()
            .HasOne(s => s.Company)
            .WithMany(c => c.Subscriptions)
            .HasForeignKey(s => s.CompanyId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Entity<Subscription>()
            .HasOne(s => s.Pharmacy)
            .WithMany(p => p.Subscriptions)
            .HasForeignKey(s => s.PharmacyId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Entity<UserRating>()
            .HasOne(ur => ur.UserProfile)
            .WithMany()
            .HasForeignKey(ur => ur.UserId)
            .HasPrincipalKey(up => up.UserId);

        builder.Entity<Feedback>()
            .HasOne(f => f.User)
            .WithMany()
            .HasForeignKey(f => f.UserId)
            .HasPrincipalKey(up => up.UserId)
            .IsRequired(false);

        builder.Entity<Payment>()
            .HasOne(p => p.Subscription)
            .WithMany()
            .HasForeignKey(p => p.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<DrugCategory>()
            .HasMany(c => c.SubCategories)
            .WithOne()
            .HasForeignKey("ParentCategoryId");

    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Infrastructure.Data;

namespace PharmacySystem.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(
        PharmacyDbContext context, 
        UserManager<IdentityUser> userManager, 
        RoleManager<IdentityRole> roleManager)
    {
        // 0. Quick Database Fix for missing tables
        try
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[SubscriptionRenewalRequests]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE [SubscriptionRenewalRequests] (
                        [Id] int NOT NULL IDENTITY,
                        [SubscriberType] nvarchar(max) NOT NULL,
                        [PharmacyId] int NULL,
                        [CompanyId] int NULL,
                        [SubscriptionId] int NOT NULL,
                        [RequestedPeriod] nvarchar(max) NOT NULL,
                        [Amount] decimal(18,2) NOT NULL,
                        [Status] nvarchar(max) NOT NULL,
                        [AdminNotes] nvarchar(max) NULL,
                        [RejectionReason] nvarchar(max) NULL,
                        [RequestedByUserId] nvarchar(max) NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        [ReviewedByUserId] nvarchar(max) NULL,
                        [ReviewedAt] datetime2 NULL,
                        CONSTRAINT [PK_SubscriptionRenewalRequests] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_Sub_Ren_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]),
                        CONSTRAINT [FK_Sub_Ren_Pharmacies_PharmacyId] FOREIGN KEY ([PharmacyId]) REFERENCES [Pharmacies] ([Id]),
                        CONSTRAINT [FK_Sub_Ren_Subscriptions_SubscriptionId] FOREIGN KEY ([SubscriptionId]) REFERENCES [Subscriptions] ([Id]) ON DELETE CASCADE
                    );
                    CREATE INDEX [IX_Sub_Ren_CompanyId] ON [SubscriptionRenewalRequests] ([CompanyId]);
                    CREATE INDEX [IX_Sub_Ren_PharmacyId] ON [SubscriptionRenewalRequests] ([PharmacyId]);
                    CREATE INDEX [IX_Sub_Ren_SubscriptionId] ON [SubscriptionRenewalRequests] ([SubscriptionId]);
                END

                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[UserFavorites]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE [UserFavorites] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NOT NULL,
                        [EntityType] int NOT NULL,
                        [EntityId] int NOT NULL,
                        [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT [PK_UserFavorites] PRIMARY KEY ([Id])
                    );
                END

                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[UserRatings]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE [UserRatings] (
                        [Id] int NOT NULL IDENTITY,
                        [UserId] nvarchar(450) NOT NULL,
                        [EntityType] int NOT NULL,
                        [EntityId] int NOT NULL,
                        [Score] int NOT NULL,
                        [Comment] nvarchar(max) NULL,
                        [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT [PK_UserRatings] PRIMARY KEY ([Id])
                    );
                END
                
                -- Quick fix for CurrencyCode column in SubscriptionPlans
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[SubscriptionPlans]') AND name = 'CurrencyCode')
                BEGIN
                    ALTER TABLE [SubscriptionPlans] ADD [CurrencyCode] nvarchar(max) NULL;
                END
                
                -- Ensure no NULLs in CurrencyCode (Fix for SqlNullValueException)
                EXEC('UPDATE [SubscriptionPlans] SET [CurrencyCode] = ''SAR'' WHERE [CurrencyCode] IS NULL');

                -- Remove default drugs (where PharmacyId and CompanyId are both NULL)
                EXEC('DELETE FROM [Drugs] WHERE [PharmacyId] IS NULL AND [CompanyId] IS NULL');
            ");
        }
        catch { /* Fallback for safe startup */ }

        // 1. Roles Seeding
        string[] roles = { "Admin", "CompanyManager", "PharmacyManager", "Pharmacy", "Company", "User" };
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 2. Default Admin User
        var adminEmail = "admin@pharmacy.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        
        if (adminUser == null)
        {
            adminUser = new IdentityUser 
            { 
                UserName = adminEmail, 
                Email = adminEmail,
                EmailConfirmed = true 
            };
            
            var result = await userManager.CreateAsync(adminUser, "Admin@Pass123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                
                // Create UserProfile for Admin
                if (!context.UserProfiles.Any(u => u.UserId == adminUser.Id))
                {
                    await context.UserProfiles.AddAsync(new UserProfile 
                    { 
                        UserId = adminUser.Id, 
                        FullNameAr = "مدير النظام العام", 
                        UserType = UserType.Admin,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    });
                }
            }
        }
        else
        {
            // Ensure UserName and Password are correct even if user exists
            adminUser.UserName = adminEmail;
            await userManager.UpdateAsync(adminUser);
            
            var token = await userManager.GeneratePasswordResetTokenAsync(adminUser);
            await userManager.ResetPasswordAsync(adminUser, token, "Admin@Pass123");
        }

        // 3. System Configurations
        if (!context.SystemConfigurations.Any())
        {
            var configs = new List<SystemConfiguration>
            {
                new SystemConfiguration { ConfigKey = "SiteName", ConfigValue = "نظام الصيدليات الموحد - فارما سينود", Category = "عام", IsPublic = true },
                new SystemConfiguration { ConfigKey = "AdminEmail", ConfigValue = "admin@pharmacy.com", Category = "اتصال", IsPublic = true },
                new SystemConfiguration { ConfigKey = "DefaultCurrency", ConfigValue = "SAR", Category = "مالي", IsPublic = true },
                new SystemConfiguration { ConfigKey = "EnableRealTimeNotifications", ConfigValue = "true", Category = "نظام", IsPublic = false }
            };
            await context.SystemConfigurations.AddRangeAsync(configs);
        }

        // 4. Default Currencies
        if (!context.Currencies.Any())
        {
            var currencies = new List<Currency>
            {
                new Currency 
                { 
                    CurrencyCode = "SAR", 
                    Symbol = "ر.س", 
                    CurrencyNameAr = "الريال السعودي",
                    ExchangeRate = 1.0000m,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                },
                new Currency 
                { 
                    CurrencyCode = "USD", 
                    Symbol = "$", 
                    CurrencyNameAr = "الدولار الأمريكي",
                    ExchangeRate = 3.7500m,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                },
                new Currency 
                { 
                    CurrencyCode = "YER", 
                    Symbol = "ر.ي", 
                    CurrencyNameAr = "الريال اليمني",
                    ExchangeRate = 0.0150m,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                }
            };
            await context.Currencies.AddRangeAsync(currencies);
        }

        // 4.1. Default Subscription Plans
        if (!context.SubscriptionPlans.Any())
        {
            var plans = new List<SubscriptionPlan>
            {
                new SubscriptionPlan
                {
                    PlanNameAr = "صيدلية أساسية",
                    PlanType = "Pharmacy",
                    MonthlyPrice = 100,
                    YearlyPrice = 1000,
                    CurrencyCode = "SAR",
                    MaxDrugs = 500,
                    MaxUsers = 3,
                    IsActive = true,
                    IsVisible = true,
                    SortOrder = 1
                },
                new SubscriptionPlan
                {
                    PlanNameAr = "شركة مميزة",
                    PlanType = "Company",
                    MonthlyPrice = 500,
                    YearlyPrice = 5000,
                    CurrencyCode = "USD",
                    MaxDrugs = 10000,
                    MaxUsers = 20,
                    IsActive = true,
                    IsVisible = true,
                    SortOrder = 2
                }
            };
            await context.SubscriptionPlans.AddRangeAsync(plans);
        }

        // 5. Default System Settings
        if (!context.SystemSettings.Any())
        {
            var systemSettings = new SystemSettings
            {
                SystemName = "نظام الصيدليات الموحد",
                AboutUsTextAr = "نحن منصة رائدة تهدف إلى ربط الصيدليات وشركات الأدوية بنظام موحد ذكي يسهل عملية البحث عن الأدوية وإدارة المخزون وتوفير الرعاية الصحية الأفضل للمجتمع.",
                VisionAr = "أن نكون المنصة الرقمية الأولى في حلول الربط الدوائي والذكاء الاصطناعي في المنطقة.",
                MissionAr = "تمكين الصيادلة والشركات من إدارة بياناتهم بكفاءة وتقديم الخدمات الطبية للمواطنين بسهولة.",
                ValuesAr = "الخصوصية، الدقة، والابتكار المستمر في التكنولوجيا الطبية.",
                ContactEmail = "info@pharmacy.com",
                ContactPhone = "+967779205520",
                EnableAiProhibitedCheck = true,
                AllowManagerOverrideRequest = true,
                LastUpdatedAt = DateTime.Now
            };
            await context.SystemSettings.AddAsync(systemSettings);
        }

        await context.SaveChangesAsync();
    }
}

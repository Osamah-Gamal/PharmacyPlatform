using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Infrastructure.Services;

public class SubscriptionBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24);

    public SubscriptionBackgroundService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                var subscriptions = await unitOfWork.Subscriptions.GetAllAsync();
                var expiringSoon = subscriptions.Where(s => s.Status == "Active" && 
                                                           s.EndDate > DateTime.Now && 
                                                           (s.EndDate - DateTime.Now).TotalDays <= 3);

                foreach (var sub in expiringSoon)
                {
                    string? userId = null;
                    if (sub.SubscriberType == "Pharmacy" && sub.PharmacyId.HasValue)
                    {
                        var pharmacy = await unitOfWork.Pharmacies.GetByIdAsync(sub.PharmacyId.Value);
                        userId = pharmacy?.ManagerUserId;
                    }
                    else if (sub.SubscriberType == "Company" && sub.CompanyId.HasValue)
                    {
                        var company = await unitOfWork.Companies.GetByIdAsync(sub.CompanyId.Value);
                        userId = company?.ManagerUserId;
                    }

                    if (!string.IsNullOrEmpty(userId))
                    {
                        await notificationService.SendNotificationAsync(
                            userId,
                            "تنبيه انتهاء الاشتراك",
                            $"اشتراكك {sub.PlanNameAr} سينتهي خلال أقل من 3 أيام ({sub.EndDate:yyyy/MM/dd}). يرجى التجديد لضمان استمرار الخدمة.",
                            "SubscriptionExpiry",
                            sub.Id,
                            "Subscription",
                            "/Management/SubscriptionDashboard"
                        );
                    }
                }
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }
}

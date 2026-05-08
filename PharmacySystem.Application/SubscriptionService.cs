using PharmacySystem.Application.DTOs;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Application.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public SubscriptionService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    public async Task<IEnumerable<SubscriptionPlanDto>> GetPlansAsync()
    {
        var plans = await _unitOfWork.SubscriptionPlans.GetAllAsync();
        return plans.Where(p => p.IsActive).OrderBy(p => p.SortOrder).Select(p => new SubscriptionPlanDto
        {
            Id = p.Id,
            Name = p.PlanNameAr,
            PlanNameAr = p.PlanNameAr,
            MonthlyPrice = p.MonthlyPrice,
            YearlyPrice = p.YearlyPrice,
            CurrencyCode = p.CurrencyCode ?? "SAR",
            DescriptionAr = p.PlanNameAr // Fallback to name if DescriptionAr is null
        });
    }

    public async Task<SubscriptionDto?> GetActiveSubscriptionAsync(int pharmacyId, bool isCompany)
    {
        var subscriptions = await _unitOfWork.Subscriptions.GetAllAsync();
        var sub = subscriptions.FirstOrDefault(s => (isCompany ? s.CompanyId == pharmacyId : s.PharmacyId == pharmacyId) && s.Status == "Active");
        
        if (sub == null) return null;

        return new SubscriptionDto
        {
            Id = sub.Id,
            PlanNameAr = sub.PlanNameAr ?? "عام",
            StartDate = sub.StartDate,
            EndDate = sub.EndDate,
            Status = sub.Status
        };
    }

    public async Task SubmitHostingRequestAsync(HostingRequestDto dto)
    {
        var plan = await _unitOfWork.SubscriptionPlans.GetByIdAsync(dto.SelectedPlanId ?? 0);

        var request = new HostingRequest
        {
            RequestType = dto.RequestType,
            RequesterName = dto.RequesterName,
            RequesterEmail = dto.RequesterEmail,
            RequesterPhone = dto.RequesterPhone ?? "",
            RequesterPosition = dto.RequesterPosition,
            CompanyNameAr = dto.CompanyNameAr,
            CompanyCityAr = dto.CompanyCityAr,
            CompanyCountryAr = dto.CompanyCountryAr,
            CompanyAddressAr = dto.CompanyAddressAr,
            CompanyPhone = dto.CompanyPhone,
            CompanyEmail = dto.CompanyEmail,
            CommercialRegister = dto.CommercialRegister,
            TaxNumber = dto.TaxNumber,
            CompanyDescription = dto.CompanyDescription,
            PharmacyNameAr = dto.PharmacyNameAr,
            PharmacyCityAr = dto.PharmacyCityAr,
            PharmacyCountryAr = dto.PharmacyCountryAr,
            PharmacyAddressAr = dto.PharmacyAddressAr,
            PharmacyPhone = dto.PharmacyPhone,
            PharmacyEmail = dto.PharmacyEmail,
            PharmacyLicense = dto.PharmacyLicense,
            SelectedPlanId = dto.SelectedPlanId,
            SelectedPlanName = plan?.PlanNameAr ?? dto.PlanNameAr,
            SelectedPlanPrice = plan?.MonthlyPrice,
            SelectedPlanPeriod = "Monthly",
            UserId = dto.UserId,
            RequestStatus = "Pending",
            CreatedAt = DateTime.Now
        };

        await _unitOfWork.HostingRequests.AddAsync(request);
        await _unitOfWork.CompleteAsync();

        // Notify Admins
        await _notificationService.SendNotificationToAdminsAsync(
            "طلب استضافة جديد",
            $"هناك طلب استضافة جديد ({request.RequestType}) من {request.RequesterName} بانتظار المراجعة.",
            "HostingRequest",
            request.Id,
            "HostingRequest",
            "/Hosting/Dashboard"
        );
    }

    public async Task<IEnumerable<HostingRequestDto>> GetPendingRequestsAsync()
    {
        var requests = await _unitOfWork.HostingRequests.GetAllAsync();
        return requests.Where(r => r.RequestStatus == "Pending")
            .Select(MapToDto);
    }

    public async Task<IEnumerable<HostingRequestDto>> GetRequestsByUserAsync(string userId)
    {
        var requests = await _unitOfWork.HostingRequests.GetAllAsync();
        return requests.Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(MapToDto);
    }

    public async Task CancelRequestAsync(int requestId, string userId)
    {
        var request = await _unitOfWork.HostingRequests.GetByIdAsync(requestId);
        if (request == null || request.UserId != userId || request.RequestStatus != "Pending") return;
        request.RequestStatus = "Cancelled";
        await _unitOfWork.CompleteAsync();
    }

    private static HostingRequestDto MapToDto(HostingRequest r) => new()
    {
        Id = r.Id,
        RequestType = r.RequestType,
        RequestStatus = r.RequestStatus,
        RequesterName = r.RequesterName,
        RequesterEmail = r.RequesterEmail,
        RequesterPhone = r.RequesterPhone,
        RequesterPosition = r.RequesterPosition,
        UserId = r.UserId,
        CompanyNameAr = r.CompanyNameAr,
        CompanyCityAr = r.CompanyCityAr,
        CompanyCountryAr = r.CompanyCountryAr,
        CompanyAddressAr = r.CompanyAddressAr,
        CompanyPhone = r.CompanyPhone,
        CompanyEmail = r.CompanyEmail,
        CommercialRegister = r.CommercialRegister,
        TaxNumber = r.TaxNumber,
        CompanyDescription = r.CompanyDescription,
        PharmacyNameAr = r.PharmacyNameAr,
        PharmacyCityAr = r.PharmacyCityAr,
        PharmacyCountryAr = r.PharmacyCountryAr,
        PharmacyAddressAr = r.PharmacyAddressAr,
        PharmacyPhone = r.PharmacyPhone,
        PharmacyEmail = r.PharmacyEmail,
        PharmacyLicense = r.PharmacyLicense,
        PlanNameAr = r.SelectedPlanName ?? "Basic",
        PlanPrice = r.SelectedPlanPrice,
        PlanPeriod = r.SelectedPlanPeriod,
        Notes = r.Notes,
        ApprovalNotes = r.ApprovalNotes,
        RejectionReason = r.RejectionReason,
        PreferredContactMethod = r.PreferredContactMethod,
        IsRead = r.IsRead,
        CreatedAt = r.CreatedAt,
        ReviewedAt = r.ReviewedAt
    };

    public async Task ApproveRequestAsync(int requestId, string adminId, string managerUserId)
    {
        var request = await _unitOfWork.HostingRequests.GetByIdAsync(requestId);
        if (request == null) return;

        request.RequestStatus = "Approved";
        request.ReviewedBy = adminId;
        request.ReviewedAt = DateTime.Now;

        // Create the actual entity (Pharmacy or Company)
        int entityId = 0;
        if (request.RequestType == "Pharmacy")
        {
            var pharmacy = new Pharmacy
            {
                PharmacyNameAr = request.PharmacyNameAr ?? "New Pharmacy",
                Email = request.RequesterEmail,
                Phone = request.RequesterPhone ?? "000",
                Status = "Active",
                CreatedAt = DateTime.Now,
                ManagerUserId = managerUserId,
                IsActive = true,
                CountryAr = request.PharmacyCountryAr ?? "Saudi Arabia",
                CityAr = request.PharmacyCityAr ?? "Riyadh",
                AddressAr = request.PharmacyAddressAr ?? "New Node Office"
            };
            await _unitOfWork.Pharmacies.AddAsync(pharmacy);
            await _unitOfWork.CompleteAsync();
            entityId = pharmacy.Id;

            var profile = await _unitOfWork.UserProfiles.GetByIdAsync(managerUserId);
            if (profile == null)
            {
                profile = new UserProfile { UserId = managerUserId, FullNameAr = request.RequesterName ?? request.RequesterEmail ?? "User" };
                await _unitOfWork.UserProfiles.AddAsync(profile);
            }
            profile.PharmacyId = pharmacy.Id;
            profile.UserType = UserType.PharmacyManager;
            _unitOfWork.UserProfiles.Update(profile);
        }
        else if (request.RequestType == "Company")
        {
            var company = new Company
            {
                CompanyNameAr = request.CompanyNameAr ?? "New Company",
                Email = request.RequesterEmail,
                Phone = request.RequesterPhone ?? "000",
                Status = "Active",
                CreatedAt = DateTime.Now,
                ManagerUserId = managerUserId,
                IsActive = true,
                CountryAr = request.CompanyCountryAr ?? "Saudi Arabia",
                CityAr = request.CompanyCityAr ?? "Riyadh",
                AddressAr = request.CompanyAddressAr ?? "Corporate Office"
            };
            await _unitOfWork.Companies.AddAsync(company);
            // We need the ID for subsequent steps, so we keep this one save for IDs
            await _unitOfWork.CompleteAsync(); 
            entityId = company.Id;

            var profile = await _unitOfWork.UserProfiles.GetByIdAsync(managerUserId);
            if (profile == null)
            {
                profile = new UserProfile { UserId = managerUserId, FullNameAr = request.RequesterName ?? request.RequesterEmail ?? "User" };
                await _unitOfWork.UserProfiles.AddAsync(profile);
            }
            profile.CompanyId = company.Id;
            profile.UserType = UserType.CompanyManager;
            _unitOfWork.UserProfiles.Update(profile);
        }

        // Create Subscription
        var startDate = DateTime.Now;
        var endDate = request.SelectedPlanPeriod == "Yearly" ? startDate.AddYears(1) : startDate.AddMonths(1);
        
        // Final Price Verification (Avoid 0 amounts)
        var plan = await _unitOfWork.SubscriptionPlans.GetByIdAsync(request.SelectedPlanId ?? 0);
        var finalPrice = (request.SelectedPlanPrice > 0) ? request.SelectedPlanPrice : (plan?.MonthlyPrice ?? 0);

        var subscription = new Subscription
        {
            SubscriptionNumber = $"SUB-{DateTime.Now.Ticks}",
            SubscriberType = request.RequestType,
            PharmacyId = request.RequestType == "Pharmacy" ? entityId : null,
            CompanyId = request.RequestType == "Company" ? entityId : null,
            PlanId = request.SelectedPlanId ?? 1,
            PlanNameAr = request.SelectedPlanName ?? "باقة أساسية",
            PeriodType = request.SelectedPlanPeriod ?? "Monthly",
            StartDate = startDate,
            EndDate = endDate,
            Price = finalPrice ?? 0,
            TotalAmount = finalPrice ?? 0,
            Status = "Active",
            CreatedAt = DateTime.Now
        };
        await _unitOfWork.Subscriptions.AddAsync(subscription);
        // Save the subscription to the database first so we get the generated Id
        await _unitOfWork.CompleteAsync();
        
        // Create initial Payment record
        var payment = new Payment
        {
            PaymentNumber = $"PAY-{DateTime.Now.Ticks}",
            SubscriptionId = subscription.Id,
            SubscriberType = request.RequestType,
            PharmacyId = subscription.PharmacyId,
            CompanyId = subscription.CompanyId,
            Amount = subscription.TotalAmount,
            TotalAmount = subscription.TotalAmount,
            PaymentDate = DateTime.Now,
            PaymentStatus = "Completed",
            PaymentMethod = "System", // Manual approval by admin
            PeriodStart = startDate,
            PeriodEnd = endDate,
            PeriodType = subscription.PeriodType,
            CreatedAt = DateTime.Now
        };
        await _unitOfWork.Payments.AddAsync(payment);

        await _unitOfWork.CompleteAsync(); // Final save for all related items

        // Notify User
        await _notificationService.SendNotificationAsync(
            request.UserId!,
            "تمت الموافقة على طلب الاستضافة",
            $"تهانينا! تمت الموافقة على طلب استضافة ({request.RequestType}) الخاص بك. اشتراكك نشط الآن حتى تاريخ {endDate:yyyy/MM/dd}.",
            "HostingApproval",
            request.Id,
            "HostingRequest",
            "/Hosting/MyRequests"
        );
    }

    public async Task RejectRequestAsync(int requestId, string ReasonAr, string adminId)
    {
        var request = await _unitOfWork.HostingRequests.GetByIdAsync(requestId);
        if (request == null) return;

        request.RequestStatus = "Rejected";
        request.RejectionReason = ReasonAr;
        request.ReviewedBy = adminId;
        request.ReviewedAt = DateTime.Now;

        await _unitOfWork.CompleteAsync();

        // Notify User
        await _notificationService.SendNotificationAsync(
            request.UserId!,
            "تم رفض طلب الاستضافة",
            $"نعتذر، لقد تم رفض طلب الاستضافة الخاص بك. السبب: {ReasonAr}",
            "HostingRejection",
            request.Id,
            "HostingRequest",
            "/Hosting/MyRequests"
        );
    }

    public async Task MarkRequestAsReadAsync(int requestId)
    {
        var request = await _unitOfWork.HostingRequests.GetByIdAsync(requestId);
        if (request != null && !request.IsRead)
        {
            request.IsRead = true;
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task SubmitRenewalRequestAsync(int subscriptionId, int planId, string period, string userId)
    {
        var subscription = await _unitOfWork.Subscriptions.GetByIdAsync(subscriptionId);
        if (subscription == null) return;

        var newPlan = await _unitOfWork.SubscriptionPlans.GetByIdAsync(planId);
        if (newPlan != null)
        {
            var price = period == "Yearly" ? newPlan.YearlyPrice : newPlan.MonthlyPrice;
            if (price == 0 && period == "Yearly") price = newPlan.MonthlyPrice * 11; // Fallback

            subscription.PlanId = planId;
            subscription.PlanNameAr = newPlan.PlanNameAr;
            subscription.Price = price;
            subscription.TotalAmount = price;
            _unitOfWork.Subscriptions.Update(subscription);
        }

        var request = new SubscriptionRenewalRequest
        {
            SubscriptionId = subscriptionId,
            RequestedPeriod = period,
            SubscriberType = subscription.SubscriberType,
            PharmacyId = subscription.PharmacyId,
            CompanyId = subscription.CompanyId,
            Amount = subscription.Price,
            RequestedByUserId = userId,
            Status = "Pending",
            CreatedAt = DateTime.Now
        };

        await _unitOfWork.SubscriptionRenewalRequests.AddAsync(request);
        await _unitOfWork.CompleteAsync();

        // Notify Admins
        await _notificationService.SendNotificationToAdminsAsync(
            "طلب تجديد اشتراك جديد",
            $"هناك طلب تجديد اشتراك جديد لـ {subscription.PlanNameAr} ({period}) بانتظار المراجعة.",
            "RenewalRequest",
            request.Id,
            "SubscriptionRenewalRequest",
            "/Admin/Renewals"
        );
    }

    public async Task<IEnumerable<SubscriptionRenewalRequest>> GetPendingRenewalRequestsAsync()
    {
        var requests = await _unitOfWork.SubscriptionRenewalRequests.GetAllAsync();
        return requests.Where(r => r.Status == "Pending");
    }

    public async Task ApproveRenewalRequestAsync(int requestId, string adminId)
    {
        var request = await _unitOfWork.SubscriptionRenewalRequests.GetByIdAsync(requestId);
        if (request == null || request.Status != "Pending") return;

        var subscription = await _unitOfWork.Subscriptions.GetByIdAsync(request.SubscriptionId);
        if (subscription == null) return;

        request.Status = "Approved";
        request.ReviewedByUserId = adminId;
        request.ReviewedAt = DateTime.Now;

        // Update Subscription Dates
        var startDate = subscription.EndDate > DateTime.Now ? subscription.EndDate : DateTime.Now;
        var endDate = request.RequestedPeriod == "Yearly" ? startDate.AddYears(1) : startDate.AddMonths(1);

        subscription.StartDate = startDate;
        subscription.EndDate = endDate;
        subscription.Status = "Active";
        subscription.PeriodType = request.RequestedPeriod;
        _unitOfWork.Subscriptions.Update(subscription);

        // Create Payment record
        var payment = new Payment
        {
            PaymentNumber = $"PAY-REN-{DateTime.Now.Ticks}",
            SubscriptionId = subscription.Id,
            SubscriberType = subscription.SubscriberType,
            PharmacyId = subscription.PharmacyId,
            CompanyId = subscription.CompanyId,
            Amount = request.Amount,
            TotalAmount = request.Amount,
            PaymentDate = DateTime.Now,
            PaymentStatus = "Completed",
            PaymentMethod = "System",
            PeriodStart = startDate,
            PeriodEnd = endDate,
            PeriodType = request.RequestedPeriod,
            CreatedAt = DateTime.Now
        };
        await _unitOfWork.Payments.AddAsync(payment);

        await _unitOfWork.CompleteAsync();

        // Notify User
        await _notificationService.SendNotificationAsync(
            request.RequestedByUserId!,
            "تمت الموافقة على تجديد الاشتراك",
            $"تمت الموافقة على طلب تجديد اشتراكك ({request.RequestedPeriod}). اشتراكك الجديد نشط الآن حتى تاريخ {endDate:yyyy/MM/dd}.",
            "RenewalApproval",
            request.Id,
            "SubscriptionRenewalRequest",
            "/Management/SubscriptionDashboard"
        );
    }

    public async Task RejectRenewalRequestAsync(int requestId, string ReasonAr, string adminId)
    {
        var request = await _unitOfWork.SubscriptionRenewalRequests.GetByIdAsync(requestId);
        if (request == null || request.Status != "Pending") return;

        request.Status = "Rejected";
        request.RejectionReason = ReasonAr;
        request.ReviewedByUserId = adminId;
        request.ReviewedAt = DateTime.Now;

        await _unitOfWork.CompleteAsync();

        // Notify User
        await _notificationService.SendNotificationAsync(
            request.RequestedByUserId!,
            "نعتذر، تم رفض طلب تجديد الاشتراك",
            $"لم تتم الموافقة على طلب تجديد اشتراكك. السبب: {ReasonAr}",
            "RenewalRejection",
            request.Id,
            "SubscriptionRenewalRequest",
            "/Management/SubscriptionDashboard"
        );
    }

    public async Task<IEnumerable<SubscriptionRenewalRequest>> GetRenewalRequestsByUserAsync(string userId)
    {
        var all = await _unitOfWork.SubscriptionRenewalRequests.GetAllAsync();
        return all.Where(r => r.RequestedByUserId == userId).OrderByDescending(r => r.CreatedAt).ToList();
    }

    public async Task MarkRenewalRequestAsReadAsync(int requestId)
    {
        var request = await _unitOfWork.SubscriptionRenewalRequests.GetByIdAsync(requestId);
        if (request != null && !request.IsRead)
        {
            request.IsRead = true;
            await _unitOfWork.CompleteAsync();
        }
    }
}



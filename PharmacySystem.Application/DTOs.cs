using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Application.DTOs;

#region Core DTOs
public class CompanyDto
{
    public int Id { get; set; }
    public string CompanyNameAr { get; set; } = string.Empty;
    public string CountryAr { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public int DrugsCount { get; set; }
    public string? Logo { get; set; }
}

public class PharmacyDto
{
    public int Id { get; set; }
    public string PharmacyNameAr { get; set; } = string.Empty;
    public string CityAr { get; set; } = string.Empty;
    public string? District { get; set; }
    public string Status { get; set; } = "Pending";
    public int InventoryCount { get; set; }
    public string? Logo { get; set; }
}
#endregion

#region Drug & Medical DTOs
public class DrugDto
{
    public int Id { get; set; }
    public string TradeNameAr { get; set; } = string.Empty;
    public string ScientificNameAr { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string CategoryNameAr { get; set; } = string.Empty;
    public string ManufacturerNameAr { get; set; } = string.Empty;
    public bool IsForbidden { get; set; }
    public decimal Price { get; set; }
    public List<string> Ingredients { get; set; } = new();
    public DateTime ExpirationDate { get; set; }
    public bool IsActive { get; set; }
    public string? BatchNumber { get; set; }
    public string? RegistrationNumber { get; set; }
    public DateTime ProductionDate { get; set; }
}

public class DrugCategoryDto
{
    public int Id { get; set; }
    public string CategoryNameAr { get; set; } = string.Empty;
}

public class ForbiddenIngredientDto
{
    public int Id { get; set; }
    public string IngredientNameAr { get; set; } = string.Empty;
    public string ReasonAr { get; set; } = string.Empty;
}
#endregion

#region Inventory & Sales DTOs
public class InventoryDto
{
    public int Id { get; set; }
    public string DrugNameAr { get; set; } = string.Empty;
    public string? BatchNumber { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
}

public class PrescriptionDto
{
    public int Id { get; set; }
    public string PrescriptionNumber { get; set; } = string.Empty;
    public string PatientNameAr { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
#endregion

#region Subscription DTOs
public class HostingRequestDto
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "نوع الطلب مطلوب")]
    public string RequestType { get; set; } = string.Empty;
    public string RequestStatus { get; set; } = "Pending";
    
    // Requester
    [Required(ErrorMessage = "اسم مقدم الطلب مطلوب")]
    public string RequesterName { get; set; } = string.Empty;
    public string RequesterEmail { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    public string? RequesterPhone { get; set; }
    public string? RequesterPosition { get; set; }
    public string? UserId { get; set; }
    
    // Company details
    public string? CompanyNameAr { get; set; }
    public string? CompanyCityAr { get; set; }
    public string? CompanyCountryAr { get; set; }
    public string? CompanyAddressAr { get; set; }
    public string? CompanyPhone { get; set; }
    public string? CompanyEmail { get; set; }
    public string? CommercialRegister { get; set; }
    public string? TaxNumber { get; set; }
    public string? CompanyDescription { get; set; }
    
    // Pharmacy details
    public string? PharmacyNameAr { get; set; }
    public string? PharmacyCityAr { get; set; }
    public string? PharmacyCountryAr { get; set; }
    public string? PharmacyAddressAr { get; set; }
    public string? PharmacyPhone { get; set; }
    public string? PharmacyEmail { get; set; }
    public string? PharmacyLicense { get; set; }
    public string? PharmacyDistrictAr { get; set; }
    
    // Plan
    public int? SelectedPlanId { get; set; }
    public string PlanNameAr { get; set; } = string.Empty;
    public decimal? PlanPrice { get; set; }
    public string? PlanPeriod { get; set; }
    
    // Notes
    public string? Notes { get; set; }
    public string? ApprovalNotes { get; set; }
    public string? RejectionReason { get; set; }
    public string? PreferredContactMethod { get; set; }
    
    // Dates
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
}

public class SubscriptionDto
{
    public int Id { get; set; }
    public string PlanNameAr { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
#endregion

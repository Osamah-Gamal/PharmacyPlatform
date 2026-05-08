using PharmacySystem.Application.DTOs;

namespace PharmacySystem.Web.Models
{
    public class HomeViewModel
    {
        public IEnumerable<PharmacyDto> FeaturedPharmacies { get; set; } = new List<PharmacyDto>();
        public IEnumerable<CompanyDto> TopManufacturers { get; set; } = new List<CompanyDto>();

        //
        public List<PharmacySystem.Application.DTOs.PharmacyDto> AllPharmacies { get; set; } = new();
        public List<PharmacySystem.Application.DTOs.CompanyDto> AllCompanies { get; set; } = new();
        public int TotalPharmacies { get; set; }
        public int TotalCompanies { get; set; }
        public int TotalDrugs { get; set; }
        public int TotalUsers { get; set; }
        public int TotalReviews { get; set; }
    }
}

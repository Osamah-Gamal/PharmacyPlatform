using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Infrastructure.Data;

namespace PharmacySystem.Infrastructure.Repositories;

public class PharmacyRepository : GenericRepository<Pharmacy>, IPharmacyRepository
{
    public PharmacyRepository(PharmacyDbContext context) : base(context) { }
}

using Application.Contracts;
using Domain;
using Infrastructure.Implementation.Common;
using Infrastructure.Persistence;

namespace Infrastructure.Implementation
{
    public class ActivityRepository : GenericRepository<Activity>, IActivityRepository
    {
        public ActivityRepository(AppDbContext appDbContext) : base(appDbContext)
        {
        }
    }
}

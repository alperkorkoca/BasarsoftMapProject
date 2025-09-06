using GeoApiProject.Data;
using GeoApiProject.Entities;

namespace GeoApiProject.Repositories
{
    public class PointRepository : GenericRepository<Point>, IPointRepository
    {
        public PointRepository(AppDbContext context) : base(context)
        {
        }
    }
}

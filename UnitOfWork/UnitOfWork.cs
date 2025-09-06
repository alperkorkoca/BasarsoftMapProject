using GeoApiProject.Data;
using GeoApiProject.Entities;
using GeoApiProject.Repositories;
using System.Threading.Tasks;

namespace GeoApiProject.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IGenericRepository<Point> _points;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Point> Points => _points ??= new GenericRepository<Point>(_context);

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}

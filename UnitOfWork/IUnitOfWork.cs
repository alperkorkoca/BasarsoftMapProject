using GeoApiProject.Repositories;
using GeoApiProject.Entities;
using System.Threading.Tasks;

namespace GeoApiProject.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Point> Points { get; }
        Task<int> CompleteAsync();
    }
}

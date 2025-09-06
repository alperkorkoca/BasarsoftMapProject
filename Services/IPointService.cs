using GeoApiProject.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GeoApiProject.Services
{
    public interface IPointService
    {
        Task<IEnumerable<Point>> GetAllAsync();
        Task<Point> GetByIdAsync(int id);
        Task<string> AddAsync(Point point);
        Task<string> AddRangeAsync(IEnumerable<Point> points);
        Task<string> UpdateAsync(Point point);
        Task<string> DeleteAsync(int id);

        /// <summary>
        /// Pagination ile noktaları getirir
        /// </summary>
        /// <param name="pageNumber">Sayfa numarası (1-based)</param>
        /// <param name="pageSize">Sayfa başına kayıt sayısı</param>
        /// <param name="sortField">Sıralama alanı (Id, Name)</param>
        /// <param name="sortOrder">Sıralama yönü (asc, desc)</param>
        /// <returns>Sayfalanmış nokta listesi</returns>
        Task<IEnumerable<Point>> GetPagedAsync(int pageNumber, int pageSize, string sortField, string sortOrder);

        /// <summary>
        /// Toplam nokta sayısını getirir
        /// </summary>
        /// <returns>Toplam kayıt sayısı</returns>
        Task<int> GetCountAsync();
    }
}
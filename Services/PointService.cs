using GeoApiProject.Data;
using GeoApiProject.Entities;
using GeoApiProject.Helpers;
using GeoApiProject.Resources;
using GeoApiProject.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GeoApiProject.Services
{
    public class PointService : IPointService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public PointService(IUnitOfWork unitOfWork, AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        public async Task<IEnumerable<Point>> GetAllAsync()
        {
            var entities = await _context.Points
                .Where(p => p.Geometry != null) // null olanları filtrele
                .ToListAsync();

            // Entity -> DTO dönüşümü
            return entities.Select(e => new Point
            {
                Id = e.Id,
                Name = e.Name,
                Geometry = e.Geometry
            });
        }

        public async Task<Point> GetByIdAsync(int id)
        {
            var point = await _unitOfWork.Points.GetByIdAsync(id);
            if (point == null) throw new KeyNotFoundException("Point not found");
            return point;
        }

        public async Task<string> AddAsync(Point point)
        {
            try
            {
                // WKT'yi Geometry'ye dönüştür
                point.Geometry = GeometryHelper.ConvertWktToGeometry(point.WKT);
                await _unitOfWork.Points.AddAsync(point);
                await _unitOfWork.CompleteAsync();
                return "Point added successfully";
            }
            catch (Exception ex)
            {
                return $"Error adding point: {ex.Message}";
            }
        }

        public async Task<string> AddRangeAsync(IEnumerable<Point> points)
        {
            try
            {
                foreach (var point in points)
                {
                    point.Geometry = GeometryHelper.ConvertWktToGeometry(point.WKT);
                }

                await _unitOfWork.Points.AddRangeAsync(points);
                await _unitOfWork.CompleteAsync();
                return "Points added successfully";
            }
            catch (Exception ex)
            {
                return $"Error adding points: {ex.Message}";
            }
        }

        public async Task<string> UpdateAsync(Point point)
        {
            try
            {
                var existingPoint = await _unitOfWork.Points.GetByIdAsync(point.Id);
                if (existingPoint == null) throw new KeyNotFoundException("Point not found");

                existingPoint.Name = point.Name;
                existingPoint.WKT = point.WKT;
                existingPoint.Geometry = GeometryHelper.ConvertWktToGeometry(point.WKT);

                _unitOfWork.Points.Update(existingPoint);
                await _unitOfWork.CompleteAsync();
                return "Point updated successfully";
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return $"Error updating point: {ex.Message}";
            }
        }

        public async Task<string> DeleteAsync(int id)
        {
            try
            {
                var point = await _unitOfWork.Points.GetByIdAsync(id);
                if (point == null) throw new KeyNotFoundException("Point not found");

                _unitOfWork.Points.Delete(point);
                await _unitOfWork.CompleteAsync();
                return "Point deleted successfully";
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return $"Error deleting point: {ex.Message}";
            }
        }

        public async Task<IEnumerable<Point>> GetPagedAsync(int pageNumber, int pageSize, string sortField, string sortOrder)
        {
            // Validasyon
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100; // Maximum sayfa boyutu

            var query = _context.Points
                .Where(p => p.Geometry != null)
                .AsQueryable();

            // Sıralama
            query = ApplySorting(query, sortField, sortOrder);

            // Sayfalama
            var points = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new Point
                {
                    Id = p.Id,
                    Name = p.Name,
                    WKT = p.WKT,
                    Geometry = p.Geometry
                })
                .ToListAsync();

            return points;
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.Points
                .Where(p => p.Geometry != null)
                .CountAsync();
        }

        private IQueryable<Point> ApplySorting(IQueryable<Point> query, string sortField, string sortOrder)
        {
            var isDescending = sortOrder?.ToLower() == "desc";

            return sortField?.ToLower() switch
            {
                "name" => isDescending
                    ? query.OrderByDescending(p => p.Name)
                    : query.OrderBy(p => p.Name),

                "id" => isDescending
                    ? query.OrderByDescending(p => p.Id)
                    : query.OrderBy(p => p.Id),

                _ => query.OrderBy(p => p.Id) // Default sıralama
            };
        }
    }
}
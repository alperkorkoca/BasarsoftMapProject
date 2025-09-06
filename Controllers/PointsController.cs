using GeoApiProject.DTOs;
using GeoApiProject.Entities;
using GeoApiProject.Helpers;
using GeoApiProject.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GeoApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PointsController : ControllerBase
    {
        private readonly IPointService _service;

        public PointsController(IPointService service)
        {
            _service = service;
        }

        // GET: api/points/getall
        [HttpGet("getall")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortField = "Id",
            [FromQuery] string sortOrder = "asc")
        {
            try
            {
                // Toplam kayıt sayısını al
                var totalCount = await _service.GetCountAsync();

                // Sayfalama için verileri al
                var points = await _service.GetPagedAsync(pageNumber, pageSize, sortField, sortOrder);

                var dtoList = points.Select(p => new PointResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    WKT = p.Geometry?.AsText(),
                    Geometry = p.Geometry?.AsText()
                }).ToList();

                // Pagination bilgileri ile birlikte dön
                var response = new PagedApiResponse<IEnumerable<PointResponseDto>>(
                    dtoList,
                    "Points retrieved successfully",
                    totalCount,
                    pageNumber,
                    pageSize,
                    (int)Math.Ceiling(totalCount / (double)pageSize)
                );

                return Ok(response);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>(
                    null,
                    $"An error occurred while retrieving points: {ex.Message}",
                    false
                ));
            }
        }


        // GET: api/points/getbyid/{id}
        [HttpGet("getbyid/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var point = await _service.GetByIdAsync(id);

                var dto = new PointResponseDto
                {
                    Id = point.Id,
                    Name = point.Name,
                    WKT = point.WKT,
                    Geometry = point.Geometry?.AsText()
                };

                return Ok(new ApiResponse<PointResponseDto>(dto, "Point retrieved successfully"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object>(null, ex.Message, false));
            }
        }

        // POST: api/points/add
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] PointDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<object>(null, "Validation failed", false));

            var point = new Point { Name = dto.name, WKT = dto.WKT };
            var message = await _service.AddAsync(point);

            var responseDto = new PointResponseDto
            {
                Id = point.Id,
                Name = point.Name,
                WKT = point.WKT,
                Geometry = point.Geometry?.AsText()
            };

            return Ok(new ApiResponse<PointResponseDto>(responseDto, message));
        }

        // POST: api/points/addrange
        [HttpPost("addrange")]
        public async Task<IActionResult> AddRange([FromBody] IEnumerable<PointDto> dtos)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<object>(null, "Validation failed", false));

            var points = dtos.Select(d => new Point { Name = d.name, WKT = d.WKT }).ToList();
            var message = await _service.AddRangeAsync(points);

            var dtoList = points.Select(p => new PointResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                WKT = p.WKT,
                Geometry = p.Geometry?.AsText()
            }).ToList();

            return Ok(new ApiResponse<IEnumerable<PointResponseDto>>(dtoList, message));
        }

        // PUT: api/points/update/{id}
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PointDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<object>(null, "Validation failed", false));

            try
            {
                var point = new Point { Id = id, Name = dto.name, WKT = dto.WKT };
                var message = await _service.UpdateAsync(point);

                var responseDto = new PointResponseDto
                {
                    Id = point.Id,
                    Name = point.Name,
                    WKT = point.WKT,
                    Geometry = point.Geometry?.AsText()
                };

                return Ok(new ApiResponse<PointResponseDto>(responseDto, message));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object>(null, ex.Message, false));
            }
        }

        // DELETE: api/points/delete/{id}
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var message = await _service.DeleteAsync(id);
                return Ok(new ApiResponse<object>(null, message));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object>(null, ex.Message, false));
            }
        }
    }

    // Pagination için özel response modeli
    public class PagedApiResponse<T> : ApiResponse<T>
    {
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        public PagedApiResponse(T data, string message, int totalCount, int currentPage, int pageSize, int totalPages)
            : base(data, message)
        {
            TotalCount = totalCount;
            CurrentPage = currentPage;
            PageSize = pageSize;
            TotalPages = totalPages;
        }
    }
}
namespace GeoApiProject.DTOs
{
    public class PointResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WKT { get; set; }
        public string Geometry { get; set; }   // WKT veya GeoJSON
    }
}

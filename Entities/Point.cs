using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;

namespace GeoApiProject.Entities
{
    public class Point
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string WKT { get; set; }
        public Geometry? Geometry { get; set; }  // Veritabanında saklanacak
    }
}
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;

namespace GeoApiProject.Helpers
{
    
        public static class GeometryHelper
        {
            public static Geometry ConvertWktToGeometry(string wkt)
            {
                var reader = new WKTReader();
                return reader.Read(wkt);
            }
        public static string ConvertGeometryToGeoJson(Geometry geometry)
        {
            var writer = new GeoJsonWriter();
            return writer.Write(geometry);
        }
    }
    
}

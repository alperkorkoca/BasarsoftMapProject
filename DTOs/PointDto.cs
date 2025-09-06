using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace GeoApiProject.DTOs
{
    // Basit WKT doğrulama attribute
    public class WktValidationAttribute : ValidationAttribute
    {
        // Sadece tür kontrolü yapıyoruz: POINT, LINESTRING, POLYGON
        private static readonly string pattern = @"^(POINT|LINESTRING|POLYGON)\s*\(.+\)$";

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult("WKT is required");

            string wkt = value.ToString().Trim().ToUpper();

            if (!Regex.IsMatch(wkt, pattern))
                return new ValidationResult("WKT must start with POINT(...), LINESTRING(...), or POLYGON(...)");

            return ValidationResult.Success;
        }
    }

    public class PointDto
    {
        [Required(ErrorMessage = "NameRequired")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "NameLength")]
        public string name { get; set; }

        [Required(ErrorMessage = "WktRequired")]
        [StringLength(500, ErrorMessage = "WktLength")]
        [WktValidation]  // Basit WKT kontrolü
        public string WKT { get; set; }
        
    }
}

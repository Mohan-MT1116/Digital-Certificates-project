using System.ComponentModel.DataAnnotations;

namespace DigitalCertificates.Models
{
    public class CertificateTemplate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? TemplateName { get; set; }

        public string? Description { get; set; } // added for template description
        public string? BackgroundImagePath { get; set; }
        public string? FontName { get; set; }

        public int? FontSize { get; set; }

        public float? TextPositionX { get; set; }

        public float? TextPositionY { get; set; }

        public bool? IsActive { get; set; } = true;

        public float? QrPositionX { get; set; }
        public float? QrPositionY { get; set; }

        public float? QrSize { get; set; } = 100;
    }
}

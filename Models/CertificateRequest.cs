
using DigitalCertificates.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalCertificates.Models
{
    public class CertificateRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }

        public int TemplateId { get; set; }

        [ForeignKey(nameof(TemplateId))]
        public CertificateTemplate CertificateTemplate { get; set; }

        public string CertificatePath { get; set; }

        [Required]
        public string Status { get; set; }

        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;

        public DateTime? ApprovedDate { get; set; }

        public string CertificateHash { get; set; }
    }
}
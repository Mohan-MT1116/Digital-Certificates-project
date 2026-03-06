using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DigitalCertificates.Models;

public class UserProfile
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; }

    public string FullName { get; set; }
    public string Email { get; set; }
    public string Organization { get; set; }

    public bool IsApproved { get; set; } = false;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}

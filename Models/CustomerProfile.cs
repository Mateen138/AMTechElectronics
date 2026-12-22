
using System.ComponentModel.DataAnnotations;

namespace AMTechElectronics.Models
{
    public class CustomerProfile
    {
        public int CustomerProfileId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }
    }
}

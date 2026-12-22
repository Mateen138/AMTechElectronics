
using System.ComponentModel.DataAnnotations;

namespace AMTechElectronics.Models
{
    public class Cart
    {
        public int CartId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ICollection<CartItem> CartItems { get; set; }
            = new List<CartItem>();
    }
}

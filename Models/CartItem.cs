
using System.ComponentModel.DataAnnotations;

namespace AMTechElectronics.Models
{
    public class CartItem
    {
        public int CartItemId { get; set; }

        public int CartId { get; set; }

        public Cart? Cart { get; set; }

        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}

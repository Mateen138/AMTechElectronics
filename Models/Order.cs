
using System.ComponentModel.DataAnnotations;

namespace AMTechElectronics.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public string PaymentMethod { get; set; } = "Cash on Delivery";

        public string OrderStatus { get; set; } = "Pending";

        // Delivery Address Details
        [Required]
        public string DeliveryFullName { get; set; } = string.Empty;

        [Required]
        public string DeliveryPhoneNumber { get; set; } = string.Empty;

        [Required]
        public string DeliveryStreetAddress { get; set; } = string.Empty;

        [Required]
        public string DeliveryCity { get; set; } = string.Empty;

        public string? DeliveryState { get; set; }

        public string? DeliveryPostalCode { get; set; }

        public string DeliveryCountry { get; set; } = "Pakistan";

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}


using System.ComponentModel.DataAnnotations;

namespace FreshMart.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";
        public string? CustomerUserId { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}

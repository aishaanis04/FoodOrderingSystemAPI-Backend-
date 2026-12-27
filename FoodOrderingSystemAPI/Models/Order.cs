using Microsoft.VisualBasic;

namespace FoodOrderingSystemAPI.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public DateTime OrderDate {  get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public string DeliveryAddress { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public User? User { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new();

    }
}

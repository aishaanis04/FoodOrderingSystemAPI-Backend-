namespace FoodOrderingSystemAPI.DTOs
{
    public class OrderItemDto
    {
        public int FoodItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class PlaceOrderDto
    {
        public string DeliveryAddress { get; set; } = "";
        public string Phone { get; set; } = "";
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public class UpdateStatusDto
    {
        public string Status { get; set; } = "";
    }
}
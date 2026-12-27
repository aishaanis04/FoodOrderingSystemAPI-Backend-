using Microsoft.VisualBasic;

namespace FoodOrderingSystemAPI.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Phone {  get; set; } = string.Empty;

        public string Address {  get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public List<Order> Orders { get; set; } = new();
    }
}

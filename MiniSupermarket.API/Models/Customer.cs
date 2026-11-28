namespace MiniSupermarket.API.Models
{
    // Thuc the khach hang than thiet (bai tap mo rong buoi 1)
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; } = 0;
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}

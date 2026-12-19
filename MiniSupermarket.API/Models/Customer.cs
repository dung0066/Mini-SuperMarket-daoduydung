using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

/// <summary>
/// Thực thể quản lý khách hàng thân thiết và điểm thưởng tại Tiệm Tạp hóa Ngọc Mai.
/// Ánh xạ tương ứng với bảng [Customers] trong SQL Server.
/// </summary>
[Table("Customers")]
public class Customer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên khách hàng.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên phải từ 2 đến 100 ký tự.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [StringLength(15, ErrorMessage = "Số điện thoại không vượt quá 15 ký tự.")]
    [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Địa chỉ tối đa 200 ký tự.")]
    public string? Address { get; set; }

    [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải từ 0 đến 1.000.000.")]
    public int RewardPoints { get; set; } = 0;

    [Required]
    [StringLength(50)]
    public string MembershipRank { get; set; } = "Chuẩn";

    [JsonIgnore]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

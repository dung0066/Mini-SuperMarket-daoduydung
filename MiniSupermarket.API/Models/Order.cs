using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models;

/// <summary>
/// Thực thể quản lý hóa đơn bán lẻ tại quầy thu ngân Tiệm Tạp hóa Ngọc Mai.
/// Ánh xạ tương ứng với bảng [Orders] trong SQL Server.
/// </summary>
[Table("Orders")]
public class Order
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int OrderId { get; set; }

    [Required]
    [StringLength(50)]
    public string OrderCode { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [Required]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(50)]
    public string CashierUsername { get; set; } = string.Empty;

    public int TotalItems { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal FinalAmount { get; set; }

    public int RewardPoints { get; set; } = 0;

    [ForeignKey(nameof(CustomerId))]
    public virtual Customer? Customer { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

[Table("Categories")]
public class Category
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CategoryId { get; set; }
    [Required, StringLength(100)]
    public string CategoryName { get; set; } = "";
    [StringLength(255)]
    public string? Description { get; set; }
    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

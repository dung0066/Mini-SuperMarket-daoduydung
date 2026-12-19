using System.ComponentModel;

namespace MiniSupermarket.WinForms;

public class ProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsLowStock { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string StockStatus => IsLowStock ? "Sắp hết" : "Đủ hàng";
}

/// <summary>Dòng trong giỏ hàng POS. Dùng INotifyPropertyChanged để DataGridView tự cập nhật.</summary>
public class CartItemDto : INotifyPropertyChanged
{
    private int quantity;

    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }

    public int Quantity
    {
        get => quantity;
        set
        {
            quantity = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalPrice)));
        }
    }

    public decimal TotalPrice => UnitPrice * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;
}

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string RoleLabel => Role switch
    {
        "Admin" => "Quản trị",
        "Cashier" => "Thu ngân",
        "Warehouse" => "Thủ kho",
        _ => Role
    };
    public string StatusLabel => IsActive ? "Đang hoạt động" : "Đã khóa";
}

using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var products = model.Entity<Product>();
        products.HasIndex(p => p.Barcode).IsUnique();
        products.HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);

        model.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Bánh kẹo & đồ ăn vặt", Description = "Bánh quy, bánh phủ sô-cô-la, snack" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát", Description = "Nước ngọt, nước tăng lực, nước suối" },
            new Category { CategoryId = 3, CategoryName = "Sữa các loại", Description = "Sữa tươi và thức uống lúa mạch" },
            new Category { CategoryId = 4, CategoryName = "Thực phẩm ăn liền", Description = "Mì gói, cháo ăn liền" },
            new Category { CategoryId = 5, CategoryName = "Gia vị & dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
        );
        products.HasData(
            new Product { ProductId = 1, CategoryId = 1, Barcode = "NM0001", ProductName = "Oreo 119 g", Price = 16000, StockQuantity = 16 },
            new Product { ProductId = 2, CategoryId = 1, Barcode = "NM0002", ProductName = "ChocoPie 6 cái", Price = 35000, StockQuantity = 7 },
            new Product { ProductId = 3, CategoryId = 1, Barcode = "NM0003", ProductName = "Snack O’Star 32 g", Price = 6000, StockQuantity = 31 },
            new Product { ProductId = 4, CategoryId = 2, Barcode = "NM0004", ProductName = "Coca-Cola 320 ml", Price = 11000, StockQuantity = 45 },
            new Product { ProductId = 5, CategoryId = 2, Barcode = "NM0005", ProductName = "Sting dâu 330 ml", Price = 11000, StockQuantity = 30 },
            new Product { ProductId = 6, CategoryId = 2, Barcode = "NM0006", ProductName = "Aquafina 500 ml", Price = 5000, StockQuantity = 60 },
            new Product { ProductId = 7, CategoryId = 3, Barcode = "NM0007", ProductName = "Vinamilk có đường 180 ml", Price = 8000, StockQuantity = 26 },
            new Product { ProductId = 8, CategoryId = 3, Barcode = "NM0008", ProductName = "TH true MILK 180 ml", Price = 9000, StockQuantity = 23 },
            new Product { ProductId = 9, CategoryId = 3, Barcode = "NM0009", ProductName = "Milo 180 ml", Price = 8500, StockQuantity = 8 },
            new Product { ProductId = 10, CategoryId = 4, Barcode = "NM0010", ProductName = "Hảo Hảo tôm chua cay 75 g", Price = 4500, StockQuantity = 95 },
            new Product { ProductId = 11, CategoryId = 4, Barcode = "NM0011", ProductName = "Omachi bò hầm 80 g", Price = 9500, StockQuantity = 40 },
            new Product { ProductId = 12, CategoryId = 4, Barcode = "NM0012", ProductName = "Cháo Gấu Đỏ thịt bằm 50 g", Price = 5000, StockQuantity = 29 },
            new Product { ProductId = 13, CategoryId = 5, Barcode = "NM0013", ProductName = "Nước mắm Nam Ngư 500 ml", Price = 38000, StockQuantity = 14 },
            new Product { ProductId = 14, CategoryId = 5, Barcode = "NM0014", ProductName = "Dầu Tường An 1 lít", Price = 55000, StockQuantity = 6 },
            new Product { ProductId = 15, CategoryId = 5, Barcode = "NM0015", ProductName = "Hạt nêm Knorr 170 g", Price = 18000, StockQuantity = 22 }
        );
        var customers = model.Entity<Customer>();
        customers.Property(c => c.PhoneNumber).HasColumnType("varchar(15)");
        customers.HasIndex(c => c.PhoneNumber).IsUnique();
        customers.Property(c => c.RewardPoints).HasDefaultValue(0);
        customers.Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
        customers.HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" }
        );
    }
}

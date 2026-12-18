using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

/// <summary>
/// Ngữ cảnh cơ sở dữ liệu cho hệ thống hỗ trợ thu ngân và quản lý kho — Tiệm Tạp hóa Ngọc Mai.
/// Quản lý 6 thực thể chuẩn 3NF và khởi tạo dữ liệu mẫu toàn diện (>= 15 dòng/bảng).
/// </summary>
public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);

        // =========================================================================
        // A. CẤU HÌNH RÀNG BUỘC, KHÓA NGOẠI & CHỈ MỤC DUY NHẤT (UNIQUE INDEX)
        // =========================================================================
        model.Entity<User>().HasIndex(u => u.Username).IsUnique();
        model.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();

        var products = model.Entity<Product>();
        products.HasIndex(p => p.Barcode).IsUnique();
        products.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        var customers = model.Entity<Customer>();
        customers.Property(c => c.PhoneNumber).HasColumnType("varchar(15)");
        customers.HasIndex(c => c.PhoneNumber).IsUnique();
        customers.Property(c => c.RewardPoints).HasDefaultValue(0);
        customers.Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");

        var orders = model.Entity<Order>();
        orders.HasIndex(o => o.OrderCode).IsUnique();
        orders.HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        var orderDetails = model.Entity<OrderDetail>();
        orderDetails.HasOne(d => d.Order)
            .WithMany(o => o.OrderDetails)
            .HasForeignKey(d => d.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        orderDetails.HasOne(d => d.Product)
            .WithMany(p => p.OrderDetails)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================================================================
        // B. DATA SEEDING — TIỆM TẠP HÓA NGỌC MAI (MỖI BẢNG TỐI THIỂU 15 DÒNG)
        // =========================================================================

        // 1. BẢNG USERS (15 nhân viên: Admin, Cashier, Warehouse)
        model.Entity<User>().HasData(
            new User { UserId = 1, Username = "admin", PasswordHash = "AQAAAAIAAYagAAAAEJD1LEvEc7Lr8b1LLY214GK+qi5BAVrH/zhYAYXqmbw0Nb1Z2o0543CkHOI5gRJNGA==", FullName = "Đào Duy Dũng (Chủ tiệm Ngọc Mai)", Role = "Admin", IsActive = true },
            new User { UserId = 2, Username = "cashier", PasswordHash = "AQAAAAIAAYagAAAAEBMlEHt1w65Qx9CwiVSCYuBQBYv7ZFDOKaD5iWPFcyjvfA5GMaD8Z+L1i+1PXnQ1lg==", FullName = "Nguyễn Ngọc Mai (Thu ngân ca sáng)", Role = "Cashier", IsActive = true },
            new User { UserId = 3, Username = "manager01", PasswordHash = "AQAAAAIAAYagAAAAEGmE38zuceOEnR298ROjVFzLCmzgTdp/GAgVrtSYM+GGbbBiKsV8D2jW4Lkc6PUFmw==", FullName = "Trần Minh Quân (Quản lý cửa hàng)", Role = "Admin", IsActive = true },
            new User { UserId = 4, Username = "cashier02", PasswordHash = "AQAAAAIAAYagAAAAEHuJX6CuTrUbg+OFRPkgPgvlZ/cA4bYGZ1HnzNEwkt4KinCiMSTFY9gJsHla4Qd4wQ==", FullName = "Lê Thị Thu Hà (Thu ngân ca chiều)", Role = "Cashier", IsActive = true },
            new User { UserId = 5, Username = "cashier03", PasswordHash = "AQAAAAIAAYagAAAAENgpVZUqE8Ep9grhW2g0qYKquOmXwl4vcBTC9BoeDbHPBAYXlBaK9NQIoKVudjhJog==", FullName = "Phạm Gia Bảo (Thu ngân ca tối)", Role = "Cashier", IsActive = true },
            new User { UserId = 6, Username = "cashier04", PasswordHash = "AQAAAAIAAYagAAAAEKH7c7741L85srB5VF+/+t3KFD94oY6bFEyi1B7l/8Bh9gTzjXfVevFCgEhKyK3RgA==", FullName = "Hoàng Yến Nhi (Thu ngân cuối tuần)", Role = "Cashier", IsActive = true },
            new User { UserId = 7, Username = "cashier05", PasswordHash = "AQAAAAIAAYagAAAAEAlhp/UDtxkanzYOTA0opca56f9dLvDyCfuSKp1dzSzllI3rVwCU3Is3F7TVtHI0Yw==", FullName = "Vũ Quốc Huy (Thu ngân quầy 2)", Role = "Cashier", IsActive = true },
            new User { UserId = 8, Username = "cashier06", PasswordHash = "AQAAAAIAAYagAAAAEBqgMMTbBOEmiyJ0KAE/aHcvwN2/JQWg0dM0tsbJflSbCrX6dLEjV2q5IS87QsfISQ==", FullName = "Đỗ Thảo Vy (Thu ngân quầy 2)", Role = "Cashier", IsActive = true },
            new User { UserId = 9, Username = "cashier07", PasswordHash = "AQAAAAIAAYagAAAAEBkLksPcKB1VM7tGxifUs7L+YvWwry88Y4p93Yj4CsRhvSzy+A8PELL0FsdgU8YRBA==", FullName = "Ngô Đức Anh (Thu ngân bán thời gian)", Role = "Cashier", IsActive = true },
            new User { UserId = 10, Username = "cashier08", PasswordHash = "AQAAAAIAAYagAAAAEPcB6RSjHVBZ+qu521dgtyDAK+79cNPyJnsxVgmk26CQjl1QC328IsozQQqJvlAUdw==", FullName = "Bùi Thanh Trúc (Thu ngân bán thời gian)", Role = "Cashier", IsActive = true },
            new User { UserId = 11, Username = "cashier09", PasswordHash = "AQAAAAIAAYagAAAAEMcSFWjVHHKsZJkDt5aQ/fD9GZLYreD4ujfvPeC8DANaTQRDQA02OK5bKj6jnFldow==", FullName = "Mai Phương Thảo (Hỗ trợ quầy POS)", Role = "Cashier", IsActive = true },
            new User { UserId = 12, Username = "warehouse01", PasswordHash = "AQAAAAIAAYagAAAAEFkIoFbw0Xs6Ck5cd3jzQlfG4JvQTuX0xsY02sHmyvJqtpFjWKnpiL+kOC3el2Y9Yg==", FullName = "Đặng Văn Hùng (Thủ kho Ngọc Mai)", Role = "Warehouse", IsActive = true },
            new User { UserId = 13, Username = "warehouse02", PasswordHash = "AQAAAAIAAYagAAAAEJRHpJxXSaYFAN0PmvvHy1g02IlVfV4iIxGJCRkXP5lvimPQQVJC3OQQEnmR1pY3eg==", FullName = "Trương Minh Khôi (Nhân viên nhập kho)", Role = "Warehouse", IsActive = true },
            new User { UserId = 14, Username = "warehouse03", PasswordHash = "AQAAAAIAAYagAAAAEBU0XHQj30JNWdf1lutSGiUQJ5VGyqVthBS6Q/bJLT49Wy+3F6A3bn+dCJ9b4QEklg==", FullName = "Lý Hải Đăng (Nhân viên kiểm kê kho)", Role = "Warehouse", IsActive = true },
            new User { UserId = 15, Username = "staff_lock", PasswordHash = "AQAAAAIAAYagAAAAELXH/YfPOcCKhVSIWYXfLO3ZFZeFjbnoPAAajZbYIKiqTjTs6a3z0iTHeYNIozbN1g==", FullName = "Hồ Minh Tâm (Nhân viên đã nghỉ việc)", Role = "Cashier", IsActive = false }
        );

        // 2. BẢNG CATEGORIES (15 nhóm hàng tạp hóa Ngọc Mai)
        model.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Bánh kẹo & đồ ăn vặt", Description = "Bánh quy, bánh phủ sô-cô-la, snack khoai tây" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát", Description = "Nước ngọt lon, nước tăng lực, nước suối đóng chai" },
            new Category { CategoryId = 3, CategoryName = "Sữa các loại", Description = "Sữa tươi tiệt trùng, sữa chua và thức uống lúa mạch" },
            new Category { CategoryId = 4, CategoryName = "Thực phẩm ăn liền", Description = "Mì gói, phở gói, cháo ăn liền tiện lợi" },
            new Category { CategoryId = 5, CategoryName = "Gia vị & dầu ăn", Description = "Nước mắm, hạt nêm, đường, muối, dầu thực vật" },
            new Category { CategoryId = 6, CategoryName = "Đồ hộp & chế biến sẵn", Description = "Cá nục sốt cà, thịt hộp, pate gan, xúc xích tiệt trùng" },
            new Category { CategoryId = 7, CategoryName = "Hóa phẩm tẩy rửa", Description = "Nước rửa chén, nước giặt xả, nước lau sàn nhà" },
            new Category { CategoryId = 8, CategoryName = "Chăm sóc cá nhân", Description = "Dầu gội đầu, sữa tắm, kem đánh răng, xà phòng cục" },
            new Category { CategoryId = 9, CategoryName = "Đồ gia dụng tiện ích", Description = "Khăn giấy rút, túi rác tự hủy, màng bọc thực phẩm, pin tiểu" },
            new Category { CategoryId = 10, CategoryName = "Gạo, đậu & nông sản khô", Description = "Gạo ST25 đóng túi, đậu xanh, đậu phộng, nấm mèo khô" },
            new Category { CategoryId = 11, CategoryName = "Trà, cà phê & ngũ cốc", Description = "Cà phê hòa tan G7, trà túi lọc, bột ngũ cốc dinh dưỡng" },
            new Category { CategoryId = 12, CategoryName = "Thực phẩm đông lạnh", Description = "Cá viên, bò viên, xúc xích tươi, bánh bao hấp" },
            new Category { CategoryId = 13, CategoryName = "Văn phòng phẩm tạp hóa", Description = "Bút bi Thiên Long, vở học sinh, băng keo, kéo cắt giấy" },
            new Category { CategoryId = 14, CategoryName = "Đồ dùng mẹ & bé", Description = "Khăn ướt trẻ em, tã dán gói nhỏ, sữa bột pha sẵn" },
            new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói quầy thu ngân", Description = "Túi xốp sinh học, giấy in hóa đơn nhiệt K80, tem giá" }
        );

        // 3. BẢNG PRODUCTS (20 mặt hàng tạp hóa Ngọc Mai — mã nội bộ NM0001..NM0020)
        products.HasData(
            new Product { ProductId = 1, CategoryId = 1, Barcode = "NM0001", ProductName = "Bánh quy Oreo Vani 119g", Price = 16000m, StockQuantity = 16 },
            new Product { ProductId = 2, CategoryId = 1, Barcode = "NM0002", ProductName = "Bánh ChocoPie Orion hộp 6 cái", Price = 35000m, StockQuantity = 7 },
            new Product { ProductId = 3, CategoryId = 1, Barcode = "NM0003", ProductName = "Snack khoai tây O’Star 32g", Price = 6000m, StockQuantity = 31 },
            new Product { ProductId = 4, CategoryId = 2, Barcode = "NM0004", ProductName = "Nước ngọt Coca-Cola lon 320ml", Price = 11000m, StockQuantity = 45 },
            new Product { ProductId = 5, CategoryId = 2, Barcode = "NM0005", ProductName = "Nước tăng lực Sting dâu 330ml", Price = 11000m, StockQuantity = 30 },
            new Product { ProductId = 6, CategoryId = 2, Barcode = "NM0006", ProductName = "Nước suối Aquafina chai 500ml", Price = 5000m, StockQuantity = 60 },
            new Product { ProductId = 7, CategoryId = 3, Barcode = "NM0007", ProductName = "Sữa tươi Vinamilk có đường 180ml", Price = 8000m, StockQuantity = 26 },
            new Product { ProductId = 8, CategoryId = 3, Barcode = "NM0008", ProductName = "Sữa tươi TH true MILK 180ml", Price = 9000m, StockQuantity = 23 },
            new Product { ProductId = 9, CategoryId = 3, Barcode = "NM0009", ProductName = "Thức uống lúa mạch Milo 180ml", Price = 8500m, StockQuantity = 8 },
            new Product { ProductId = 10, CategoryId = 4, Barcode = "NM0010", ProductName = "Mì Hảo Hảo tôm chua cay 75g", Price = 4500m, StockQuantity = 95 },
            new Product { ProductId = 11, CategoryId = 4, Barcode = "NM0011", ProductName = "Mì Omachi xốt bò hầm 80g", Price = 9500m, StockQuantity = 40 },
            new Product { ProductId = 12, CategoryId = 4, Barcode = "NM0012", ProductName = "Cháo Gấu Đỏ thịt bằm 50g", Price = 5000m, StockQuantity = 29 },
            new Product { ProductId = 13, CategoryId = 5, Barcode = "NM0013", ProductName = "Nước mắm Nam Ngư chai 500ml", Price = 38000m, StockQuantity = 14 },
            new Product { ProductId = 14, CategoryId = 5, Barcode = "NM0014", ProductName = "Dầu ăn Tường An chai 1 lít", Price = 55000m, StockQuantity = 6 },
            new Product { ProductId = 15, CategoryId = 5, Barcode = "NM0015", ProductName = "Hạt nêm Knorr thịt thăn 170g", Price = 18000m, StockQuantity = 22 },
            new Product { ProductId = 16, CategoryId = 6, Barcode = "NM0016", ProductName = "Cá nục sốt cà Ba Cô Gái 155g", Price = 19000m, StockQuantity = 35 },
            new Product { ProductId = 17, CategoryId = 7, Barcode = "NM0017", ProductName = "Nước rửa chén Sunlight chanh 750g", Price = 29000m, StockQuantity = 18 },
            new Product { ProductId = 18, CategoryId = 8, Barcode = "NM0018", ProductName = "Kem đánh răng P/S Bảo vệ 123 180g", Price = 32000m, StockQuantity = 25 },
            new Product { ProductId = 19, CategoryId = 9, Barcode = "NM0019", ProductName = "Khăn giấy rút Pulppy gói 250 tờ", Price = 24000m, StockQuantity = 9 },
            new Product { ProductId = 20, CategoryId = 11, Barcode = "NM0020", ProductName = "Cà phê hòa tan G7 3in1 hộp 18 gói", Price = 58000m, StockQuantity = 15 }
        );

        // 4. BẢNG CUSTOMERS (15 khách hàng thân thiết Tiệm Tạp hóa Ngọc Mai)
        customers.HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901122334", Address = "12 Nguyễn Trãi, Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị Bích", PhoneNumber = "0918877665", Address = "45 Võ Văn Tần, Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn Cường", PhoneNumber = "0983344556", Address = "88 Quang Trung, Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Phan Văn Trị, Quận Gò Vấp, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Quận Tân Bình, TP. HCM", RewardPoints = 210, MembershipRank = "Bạc" },
            new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Quận 10, TP. HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Quận 7, TP. HCM", RewardPoints = 410, MembershipRank = "Vàng" },
            new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Quận Bình Tân, TP. HCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Quận 4, TP. HCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Quận 12, TP. HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Võ Văn Ngân, TP. Thủ Đức, TP. HCM", RewardPoints = 180, MembershipRank = "Bạc" },
            new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Quận Tân Phú, TP. HCM", RewardPoints = 290, MembershipRank = "Bạc" },
            new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Quận 8, TP. HCM", RewardPoints = 480, MembershipRank = "Vàng" },
            new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Quận 5, TP. HCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
        );

        // 5. BẢNG ORDERS (15 hóa đơn bán lẻ phát sinh tại quầy Tiệm Tạp hóa Ngọc Mai)
        orders.HasData(
            new Order { OrderId = 1, OrderCode = "NM20261001-001", CreatedDate = new DateTime(2026, 10, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier", TotalItems = 3, FinalAmount = 35000m, RewardPoints = 3 },
            new Order { OrderId = 2, OrderCode = "NM20261001-002", CreatedDate = new DateTime(2026, 10, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier", TotalItems = 2, FinalAmount = 46000m, RewardPoints = 4 },
            new Order { OrderId = 3, OrderCode = "NM20261001-003", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 10, FinalAmount = 45000m, RewardPoints = 4 },
            new Order { OrderId = 4, OrderCode = "NM20261002-001", CreatedDate = new DateTime(2026, 10, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 36000m, RewardPoints = 3 },
            new Order { OrderId = 5, OrderCode = "NM20261002-002", CreatedDate = new DateTime(2026, 10, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 93000m, RewardPoints = 9 },
            new Order { OrderId = 6, OrderCode = "NM20261003-001", CreatedDate = new DateTime(2026, 10, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 70000m, RewardPoints = 7 },
            new Order { OrderId = 7, OrderCode = "NM20261003-002", CreatedDate = new DateTime(2026, 10, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 5, FinalAmount = 25000m, RewardPoints = 2 },
            new Order { OrderId = 8, OrderCode = "NM20261004-001", CreatedDate = new DateTime(2026, 10, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 73000m, RewardPoints = 7 },
            new Order { OrderId = 9, OrderCode = "NM20261004-002", CreatedDate = new DateTime(2026, 10, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 23000m, RewardPoints = 2 },
            new Order { OrderId = 10, OrderCode = "NM20261005-001", CreatedDate = new DateTime(2026, 10, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 82000m, RewardPoints = 8 },
            new Order { OrderId = 11, OrderCode = "NM20261005-002", CreatedDate = new DateTime(2026, 10, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 4, FinalAmount = 38000m, RewardPoints = 3 },
            new Order { OrderId = 12, OrderCode = "NM20261006-001", CreatedDate = new DateTime(2026, 10, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 61000m, RewardPoints = 6 },
            new Order { OrderId = 13, OrderCode = "NM20261006-002", CreatedDate = new DateTime(2026, 10, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 48000m, RewardPoints = 4 },
            new Order { OrderId = 14, OrderCode = "NM20261007-001", CreatedDate = new DateTime(2026, 10, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier07", TotalItems = 1, FinalAmount = 58000m, RewardPoints = 5 },
            new Order { OrderId = 15, OrderCode = "NM20261007-002", CreatedDate = new DateTime(2026, 10, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier", TotalItems = 2, FinalAmount = 17000m, RewardPoints = 1 }
        );

        // 6. BẢNG ORDERDETAILS (23 dòng chi tiết khớp giá và số lượng của cả 15 hóa đơn)
        orderDetails.HasData(
            // Đơn 1: 1 Oreo (16k) + 1 Coca (11k) + 1 Vinamilk (8k) = 35k
            new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 16000m, LineTotal = 16000m },
            new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 4, Quantity = 1, UnitPrice = 11000m, LineTotal = 11000m },
            new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 7, Quantity = 1, UnitPrice = 8000m, LineTotal = 8000m },
            // Đơn 2: 1 ChocoPie (35k) + 1 Sting (11k) = 46k
            new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 35000m, LineTotal = 35000m },
            new OrderDetail { OrderDetailId = 5, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 11000m, LineTotal = 11000m },
            // Đơn 3: 10 Mì Hảo Hảo (4.5k) = 45k
            new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 10, Quantity = 10, UnitPrice = 4500m, LineTotal = 45000m },
            // Đơn 4: 4 TH true MILK (9k) = 36k
            new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 8, Quantity = 4, UnitPrice = 9000m, LineTotal = 36000m },
            // Đơn 5: 1 Dầu Tường An (55k) + 1 Nước mắm Nam Ngư (38k) = 93k
            new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 14, Quantity = 1, UnitPrice = 55000m, LineTotal = 55000m },
            new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 13, Quantity = 1, UnitPrice = 38000m, LineTotal = 38000m },
            // Đơn 6: 2 ChocoPie (35k) = 70k
            new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 2, Quantity = 2, UnitPrice = 35000m, LineTotal = 70000m },
            // Đơn 7: 5 Aquafina (5k) = 25k
            new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 6, Quantity = 5, UnitPrice = 5000m, LineTotal = 25000m },
            // Đơn 8: 1 Dầu Tường An (55k) + 1 Hạt nêm Knorr (18k) = 73k
            new OrderDetail { OrderDetailId = 12, OrderId = 8, ProductId = 14, Quantity = 1, UnitPrice = 55000m, LineTotal = 55000m },
            new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 15, Quantity = 1, UnitPrice = 18000m, LineTotal = 18000m },
            // Đơn 9: 2 Snack O'Star (6k) + 1 Coca (11k) = 23k
            new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 3, Quantity = 2, UnitPrice = 6000m, LineTotal = 12000m },
            new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 4, Quantity = 1, UnitPrice = 11000m, LineTotal = 11000m },
            // Đơn 10: 1 Cà phê G7 (58k) + 1 Khăn giấy Pulppy (24k) = 82k
            new OrderDetail { OrderDetailId = 16, OrderId = 10, ProductId = 20, Quantity = 1, UnitPrice = 58000m, LineTotal = 58000m },
            new OrderDetail { OrderDetailId = 17, OrderId = 10, ProductId = 19, Quantity = 1, UnitPrice = 24000m, LineTotal = 24000m },
            // Đơn 14: 1 Cà phê G7 (58k) = 58k
            new OrderDetail { OrderDetailId = 18, OrderId = 14, ProductId = 20, Quantity = 1, UnitPrice = 58000m, LineTotal = 58000m },
            // Các dòng bổ sung dùng ID âm để tránh trùng với các ID tự tăng đã có.
            // Đơn 11: 4 Mì Omachi (9.5k) = 38k
            new OrderDetail { OrderDetailId = -19, OrderId = 11, ProductId = 11, Quantity = 4, UnitPrice = 9500m, LineTotal = 38000m },
            // Đơn 12: 1 Dầu Tường An (55k) + 1 Snack O'Star (6k) = 61k
            new OrderDetail { OrderDetailId = -20, OrderId = 12, ProductId = 14, Quantity = 1, UnitPrice = 55000m, LineTotal = 55000m },
            new OrderDetail { OrderDetailId = -21, OrderId = 12, ProductId = 3, Quantity = 1, UnitPrice = 6000m, LineTotal = 6000m },
            // Đơn 13: 2 Khăn giấy Pulppy (24k) = 48k
            new OrderDetail { OrderDetailId = -22, OrderId = 13, ProductId = 19, Quantity = 2, UnitPrice = 24000m, LineTotal = 48000m },
            // Đơn 15: 2 Milo (8.5k) = 17k
            new OrderDetail { OrderDetailId = -23, OrderId = 15, ProductId = 9, Quantity = 2, UnitPrice = 8500m, LineTotal = 17000m }
        );
    }
}

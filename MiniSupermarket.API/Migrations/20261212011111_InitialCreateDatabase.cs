using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bánh kẹo & đồ ăn vặt", "Bánh quy, bánh phủ sô-cô-la, snack" },
                    { 2, "Nước giải khát", "Nước ngọt, nước tăng lực, nước suối" },
                    { 3, "Sữa các loại", "Sữa tươi và thức uống lúa mạch" },
                    { 4, "Thực phẩm ăn liền", "Mì gói, cháo ăn liền" },
                    { 5, "Gia vị & dầu ăn", "Nước mắm, hạt nêm, dầu thực vật" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "NM0001", 1, 16000m, "Oreo 119 g", 16 },
                    { 2, "NM0002", 1, 35000m, "ChocoPie 6 cái", 7 },
                    { 3, "NM0003", 1, 6000m, "Snack O’Star 32 g", 31 },
                    { 4, "NM0004", 2, 11000m, "Coca-Cola 320 ml", 45 },
                    { 5, "NM0005", 2, 11000m, "Sting dâu 330 ml", 30 },
                    { 6, "NM0006", 2, 5000m, "Aquafina 500 ml", 60 },
                    { 7, "NM0007", 3, 8000m, "Vinamilk có đường 180 ml", 26 },
                    { 8, "NM0008", 3, 9000m, "TH true MILK 180 ml", 23 },
                    { 9, "NM0009", 3, 8500m, "Milo 180 ml", 8 },
                    { 10, "NM0010", 4, 4500m, "Hảo Hảo tôm chua cay 75 g", 95 },
                    { 11, "NM0011", 4, 9500m, "Omachi bò hầm 80 g", 40 },
                    { 12, "NM0012", 4, 5000m, "Cháo Gấu Đỏ thịt bằm 50 g", 29 },
                    { 13, "NM0013", 5, 38000m, "Nước mắm Nam Ngư 500 ml", 14 },
                    { 14, "NM0014", 5, 55000m, "Dầu Tường An 1 lít", 6 },
                    { 15, "NM0015", 5, 18000m, "Hạt nêm Knorr 170 g", 22 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

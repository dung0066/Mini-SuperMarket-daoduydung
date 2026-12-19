using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class CompleteNgocMaiSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { -23, 17000m, 15, 9, 2, 8500m },
                    { -22, 48000m, 13, 19, 2, 24000m },
                    { -21, 6000m, 12, 3, 1, 6000m },
                    { -20, 55000m, 12, 14, 1, 55000m },
                    { -19, 38000m, 11, 11, 4, 9500m }
                });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "TotalItems",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJD1LEvEc7Lr8b1LLY214GK+qi5BAVrH/zhYAYXqmbw0Nb1Z2o0543CkHOI5gRJNGA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBMlEHt1w65Qx9CwiVSCYuBQBYv7ZFDOKaD5iWPFcyjvfA5GMaD8Z+L1i+1PXnQ1lg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGmE38zuceOEnR298ROjVFzLCmzgTdp/GAgVrtSYM+GGbbBiKsV8D2jW4Lkc6PUFmw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHuJX6CuTrUbg+OFRPkgPgvlZ/cA4bYGZ1HnzNEwkt4KinCiMSTFY9gJsHla4Qd4wQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENgpVZUqE8Ep9grhW2g0qYKquOmXwl4vcBTC9BoeDbHPBAYXlBaK9NQIoKVudjhJog==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKH7c7741L85srB5VF+/+t3KFD94oY6bFEyi1B7l/8Bh9gTzjXfVevFCgEhKyK3RgA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAlhp/UDtxkanzYOTA0opca56f9dLvDyCfuSKp1dzSzllI3rVwCU3Is3F7TVtHI0Yw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBqgMMTbBOEmiyJ0KAE/aHcvwN2/JQWg0dM0tsbJflSbCrX6dLEjV2q5IS87QsfISQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBkLksPcKB1VM7tGxifUs7L+YvWwry88Y4p93Yj4CsRhvSzy+A8PELL0FsdgU8YRBA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPcB6RSjHVBZ+qu521dgtyDAK+79cNPyJnsxVgmk26CQjl1QC328IsozQQqJvlAUdw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMcSFWjVHHKsZJkDt5aQ/fD9GZLYreD4ujfvPeC8DANaTQRDQA02OK5bKj6jnFldow==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFkIoFbw0Xs6Ck5cd3jzQlfG4JvQTuX0xsY02sHmyvJqtpFjWKnpiL+kOC3el2Y9Yg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJRHpJxXSaYFAN0PmvvHy1g02IlVfV4iIxGJCRkXP5lvimPQQVJC3OQQEnmR1pY3eg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBU0XHQj30JNWdf1lutSGiUQJ5VGyqVthBS6Q/bJLT49Wy+3F6A3bn+dCJ9b4QEklg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELXH/YfPOcCKhVSIWYXfLO3ZFZeFjbnoPAAajZbYIKiqTjTs6a3z0iTHeYNIozbN1g==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: -23);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: -22);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: -21);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: -20);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: -19);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "TotalItems",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                column: "PasswordHash",
                value: "123456");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                column: "PasswordHash",
                value: "lock@123");
        }
    }
}

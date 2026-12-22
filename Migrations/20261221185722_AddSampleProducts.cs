using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AMTechElectronics.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "Laptops for work and study", true, "Laptops" },
                    { 2, "Smartphones and mobile devices", true, "Mobiles" },
                    { 3, "Computer and mobile accessories", true, "Accessories" },
                    { 4, "Desktop computers and equipment", true, "Computers" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "Description", "ImageUrl", "IsAvailable", "Name", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 1, "Reliable laptop for students and professionals", null, true, "HP Laptop", 120000m, 10 },
                    { 2, 1, "Powerful laptop for everyday work", null, true, "Dell Laptop", 145000m, 8 },
                    { 3, 2, "Modern smartphone with useful features", null, true, "Samsung Smartphone", 65000m, 15 },
                    { 4, 3, "Wireless headphones for music and calls", null, true, "Wireless Headphones", 5000m, 20 },
                    { 5, 3, "Keyboard for gaming and everyday use", null, true, "Gaming Keyboard", 7500m, 12 },
                    { 6, 4, "Desktop computer for home and office", null, true, "Desktop Computer", 180000m, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);
        }
    }
}

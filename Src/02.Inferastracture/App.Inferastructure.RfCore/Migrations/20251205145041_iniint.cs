using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App.Inferastructure.RfCore.Migrations
{
    /// <inheritdoc />
    public partial class iniint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    MainImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantity = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CartItems_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "ImageUrl", "Name" },
                values: new object[,]
                {
                    { 1, "گوشی‌های هوشمند و تبلت", "https://placehold.co/600x400/3d5a80/ffffff?text=Mobile", "موبایل و تبلت" },
                    { 2, "لپ‌تاپ، کامپیوتر و قطعات", "https://placehold.co/600x400/3d5a80/ffffff?text=Laptop", "لپ‌تاپ و کامپیوتر" },
                    { 3, "هدفون، اسپیکر، ساعت هوشمند", "https://placehold.co/600x400/3d5a80/ffffff?text=Electronics", "لوازم الکترونیکی" },
                    { 4, "کتاب‌های آموزشی و لوازم نوشت‌افزار", "https://placehold.co/600x400/3d5a80/ffffff?text=Books", "کتاب و لوازم تحریر" },
                    { 5, "لباس، کفش و اکسسوری", "https://placehold.co/600x400/3d5a80/ffffff?text=Clothing", "پوشاک" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "Balance", "Email", "FullName", "PasswordHash", "RegistrationDate", "Username" },
                values: new object[,]
                {
                    { 1, "تهران، میدان آزادی", 50000000m, "admin@example.com", "مدیر سیستم", "AQAAAAIAAYagAAAAECSRbmBrLxHcJk/NtWeq/PXjgd/auB+cLxTp04mB54gF5d9okA0VzkZ+K4Z/h2AJ3g==", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin" },
                    { 2, "مشهد، بلوار وکیل‌آباد", 10000000m, "user1@example.com", "علی محمدی", "AQAAAAIAAYagAAAAECSRbmBrLxHcJk/NtWeq/PXjgd/auB+cLxTp04mB54gF5d9okA0VzkZ+K4Z/h2AJ3g==", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user1" },
                    { 3, "اصفهان، خیابان چهارباغ", 5000000m, "user2@example.com", "فاطمه احمدی", "AQAAAAIAAYagAAAAECSRbmBrLxHcJk/NtWeq/PXjgd/auB+cLxTp04mB54gF5d9okA0VzkZ+K4Z/h2AJ3g==", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user2" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "MainImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 1, "https://placehold.co/600x400/3d5a80/ffffff?text=Samsung+S23", "گوشی سامسونگ Galaxy S23", 35000000, 50 },
                    { 2, 1, "https://placehold.co/600x400/000000/ffffff?text=iPhone+14", "گوشی آیفون 14", 45000000, 30 },
                    { 3, 1, "https://placehold.co/600x400/ff6b00/ffffff?text=Xiaomi+Note+12", "گوشی شیائومی Redmi Note 12", 12000000, 100 },
                    { 4, 2, "https://placehold.co/600x400/3d5a80/ffffff?text=Asus+Vivobook", "لپ‌تاپ ایسوس ویووبوک", 25000000, 20 },
                    { 5, 2, "https://placehold.co/600x400/000000/ffffff?text=MacBook+Pro", "لپ‌تاپ اپل مک‌بوک پرو", 75000000, 10 },
                    { 6, 3, "https://placehold.co/600x400/14213d/ffffff?text=Samsung+Headphone", "هدفون بی‌سیم سامسونگ", 3500000, 150 },
                    { 7, 3, "https://placehold.co/600x400/000000/ffffff?text=Apple+Watch", "ساعت هوشمند اپل واچ", 18000000, 25 },
                    { 8, 4, "https://placehold.co/600x400/2a9d8f/ffffff?text=Web+Design+Book", "کتاب طراحی وب پیشرفته", 250000, 200 },
                    { 9, 4, "https://placehold.co/600x400/512da8/ffffff?text=ASP.NET+Book", "کتاب آموزش ASP.NET Core", 300000, 150 },
                    { 10, 5, "https://placehold.co/600x400/e76f51/ffffff?text=Men+T-Shirt", "تی‌شرت مردانه طرح دار", 400000, 300 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_UserId_ProductId",
                table: "CartItems",
                columns: new[] { "UserId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId_ProductId",
                table: "OrderItems",
                columns: new[] { "OrderId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name",
                table: "Products",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

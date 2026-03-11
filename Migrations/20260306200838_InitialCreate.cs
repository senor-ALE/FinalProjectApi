using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProjectApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    HasWalnut = table.Column<bool>(type: "bit", nullable: true),
                    HasCheese = table.Column<bool>(type: "bit", nullable: true),
                    IsVegetarian = table.Column<bool>(type: "bit", nullable: true),
                    IsSalad = table.Column<bool>(type: "bit", nullable: true),
                    HasChocolate = table.Column<bool>(type: "bit", nullable: true),
                    HasNuts = table.Column<bool>(type: "bit", nullable: true),
                    IsColdDessert = table.Column<bool>(type: "bit", nullable: true),
                    IsCake = table.Column<bool>(type: "bit", nullable: true),
                    HasFruit = table.Column<bool>(type: "bit", nullable: true),
                    MeatType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDough = table.Column<bool>(type: "bit", nullable: true),
                    IsSpicy = table.Column<bool>(type: "bit", nullable: true),
                    IsClayPot = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Product_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Product_CategoryId",
                table: "Product",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

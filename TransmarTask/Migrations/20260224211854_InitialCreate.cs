using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransmarTask.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ALWStation",
                columns: table => new
                {
                    ALWStationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PCName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AutoStart = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALWStation", x => x.ALWStationID);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.ProductID);
                });

            migrationBuilder.CreateTable(
                name: "ALAssLine",
                columns: table => new
                {
                    ALAssLineID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALAssLine", x => x.ALAssLineID);
                    table.ForeignKey(
                        name: "FK_ALAssLine_Product_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Product",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ALAssLineWStationAllocation",
                columns: table => new
                {
                    ALAssLineWStationAllocationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ALAssLineID = table.Column<int>(type: "int", nullable: false),
                    ALWStationID = table.Column<int>(type: "int", nullable: false),
                    Sort = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALAssLineWStationAllocation", x => x.ALAssLineWStationAllocationID);
                    table.ForeignKey(
                        name: "FK_ALAssLineWStationAllocation_ALAssLine_ALAssLineID",
                        column: x => x.ALAssLineID,
                        principalTable: "ALAssLine",
                        principalColumn: "ALAssLineID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ALAssLineWStationAllocation_ALWStation_ALWStationID",
                        column: x => x.ALWStationID,
                        principalTable: "ALWStation",
                        principalColumn: "ALWStationID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ALAssLine_ProductID",
                table: "ALAssLine",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ALAssLineWStationAllocation_ALAssLineID_ALWStationID",
                table: "ALAssLineWStationAllocation",
                columns: new[] { "ALAssLineID", "ALWStationID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ALAssLineWStationAllocation_ALAssLineID_Sort",
                table: "ALAssLineWStationAllocation",
                columns: new[] { "ALAssLineID", "Sort" });

            migrationBuilder.CreateIndex(
                name: "IX_ALAssLineWStationAllocation_ALWStationID",
                table: "ALAssLineWStationAllocation",
                column: "ALWStationID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ALAssLineWStationAllocation");

            migrationBuilder.DropTable(
                name: "ALAssLine");

            migrationBuilder.DropTable(
                name: "ALWStation");

            migrationBuilder.DropTable(
                name: "Product");
        }
    }
}

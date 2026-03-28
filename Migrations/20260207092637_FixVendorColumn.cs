using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreshVeg.API.Migrations
{
    /// <inheritdoc />
    public partial class FixVendorColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VendorName",
                table: "Vendors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VendorName",
                table: "Vendors");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSubComponent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Count",
                table: "SubComponents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CustomNotes",
                table: "SubComponents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<float>(
                name: "CuttingSize_Length",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "CuttingSize_Thickness",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "CuttingSize_Width",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DetailSize_Length",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DetailSize_Thickness",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "DetailSize_Width",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FinalSize_Length",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FinalSize_Thickness",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "FinalSize_Width",
                table: "SubComponents",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<string>(
                name: "Material",
                table: "SubComponents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TotalQuantity",
                table: "SubComponents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "VeneerLayer_Inner",
                table: "SubComponents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VeneerLayer_Outer",
                table: "SubComponents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Quantity",
                table: "Components",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Count",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "CustomNotes",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "CuttingSize_Length",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "CuttingSize_Thickness",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "CuttingSize_Width",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "DetailSize_Length",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "DetailSize_Thickness",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "DetailSize_Width",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "FinalSize_Length",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "FinalSize_Thickness",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "FinalSize_Width",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "Material",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "TotalQuantity",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "VeneerLayer_Inner",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "VeneerLayer_Outer",
                table: "SubComponents");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Components");
        }
    }
}

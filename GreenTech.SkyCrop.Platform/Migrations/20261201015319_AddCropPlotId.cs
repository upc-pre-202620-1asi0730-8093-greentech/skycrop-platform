using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenTech.SkyCrop.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddCropPlotId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "plot_id",
                table: "crops",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "i_x_crops_plot_id",
                table: "crops",
                column: "plot_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "i_x_crops_plot_id",
                table: "crops");

            migrationBuilder.DropColumn(
                name: "plot_id",
                table: "crops");
        }
    }
}

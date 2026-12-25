using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modrsina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CountOfStudent",
                table: "TeacherPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentCountOfStudent",
                table: "TeacherPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Space",
                table: "TeacherPlans",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "CountOfStudent",
                table: "Plans",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountOfStudent",
                table: "TeacherPlans");

            migrationBuilder.DropColumn(
                name: "CurrentCountOfStudent",
                table: "TeacherPlans");

            migrationBuilder.DropColumn(
                name: "Space",
                table: "TeacherPlans");

            migrationBuilder.DropColumn(
                name: "CountOfStudent",
                table: "Plans");
        }
    }
}

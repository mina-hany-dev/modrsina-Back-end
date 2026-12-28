using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modrsina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanDuration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "IF COL_LENGTH('users', 'IsDeleted') IS NULL " +
                "ALTER TABLE [users] ADD [IsDeleted] bit NOT NULL DEFAULT 0;");

            migrationBuilder.AddColumn<int>(
                name: "DurationInDays",
                table: "Plans",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "users");

            migrationBuilder.DropColumn(
                name: "DurationInDays",
                table: "Plans");
        }
    }
}

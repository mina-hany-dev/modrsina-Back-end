using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modrsina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TeacherPlans_PlanId",
                table: "TeacherPlans",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherPlans_TeacherId",
                table: "TeacherPlans",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherPlans_Plans_PlanId",
                table: "TeacherPlans",
                column: "PlanId",
                principalTable: "Plans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherPlans_users_TeacherId",
                table: "TeacherPlans",
                column: "TeacherId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherPlans_Plans_PlanId",
                table: "TeacherPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherPlans_users_TeacherId",
                table: "TeacherPlans");

            migrationBuilder.DropIndex(
                name: "IX_TeacherPlans_PlanId",
                table: "TeacherPlans");

            migrationBuilder.DropIndex(
                name: "IX_TeacherPlans_TeacherId",
                table: "TeacherPlans");
        }
    }
}

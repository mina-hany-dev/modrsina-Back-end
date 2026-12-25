using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modrsina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CountOfCourses",
                table: "TeacherLevels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "userAffiliates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OldUserId = table.Column<int>(type: "int", nullable: false),
                    NewTeacherId = table.Column<int>(type: "int", nullable: false),
                    Buy = table.Column<bool>(type: "bit", nullable: false),
                    RegisterIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BuyIn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_userAffiliates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_userAffiliates_users_NewTeacherId",
                        column: x => x.NewTeacherId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_userAffiliates_users_OldUserId",
                        column: x => x.OldUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_userAffiliates_NewTeacherId",
                table: "userAffiliates",
                column: "NewTeacherId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_userAffiliates_OldUserId",
                table: "userAffiliates",
                column: "OldUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "userAffiliates");

            migrationBuilder.DropColumn(
                name: "CountOfCourses",
                table: "TeacherLevels");
        }
    }
}

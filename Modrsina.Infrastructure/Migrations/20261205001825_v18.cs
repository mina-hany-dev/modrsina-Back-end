using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modrsina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ExamProctoring",
                table: "Plans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Additions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdditionType = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Additions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Requests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ThingBuyId = table.Column<int>(type: "int", nullable: false),
                    RequestsType = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    PriceImg = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PlanId = table.Column<int>(type: "int", nullable: true),
                    TeacherPlanId = table.Column<int>(type: "int", nullable: true),
                    AdditionsId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Requests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Requests_Additions_AdditionsId",
                        column: x => x.AdditionsId,
                        principalTable: "Additions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Requests_Plans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plans",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Requests_TeacherPlans_TeacherPlanId",
                        column: x => x.TeacherPlanId,
                        principalTable: "TeacherPlans",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TeacherAdditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherPlanId = table.Column<int>(type: "int", nullable: false),
                    AdditionId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherAdditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherAdditions_Additions_AdditionId",
                        column: x => x.AdditionId,
                        principalTable: "Additions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherAdditions_TeacherPlans_TeacherPlanId",
                        column: x => x.TeacherPlanId,
                        principalTable: "TeacherPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Requests_AdditionsId",
                table: "Requests",
                column: "AdditionsId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_PlanId",
                table: "Requests",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_TeacherPlanId",
                table: "Requests",
                column: "TeacherPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAdditions_AdditionId",
                table: "TeacherAdditions",
                column: "AdditionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAdditions_TeacherPlanId",
                table: "TeacherAdditions",
                column: "TeacherPlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Requests");

            migrationBuilder.DropTable(
                name: "TeacherAdditions");

            migrationBuilder.DropTable(
                name: "Additions");

            migrationBuilder.DropColumn(
                name: "ExamProctoring",
                table: "Plans");
        }
    }
}

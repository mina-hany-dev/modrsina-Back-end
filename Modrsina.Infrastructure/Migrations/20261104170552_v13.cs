using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modrsina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AffiliateId",
                table: "userAffiliates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_userAffiliates_AffiliateId",
                table: "userAffiliates",
                column: "AffiliateId");

            migrationBuilder.AddForeignKey(
                name: "FK_userAffiliates_affiliates_AffiliateId",
                table: "userAffiliates",
                column: "AffiliateId",
                principalTable: "affiliates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_userAffiliates_affiliates_AffiliateId",
                table: "userAffiliates");

            migrationBuilder.DropIndex(
                name: "IX_userAffiliates_AffiliateId",
                table: "userAffiliates");

            migrationBuilder.DropColumn(
                name: "AffiliateId",
                table: "userAffiliates");
        }
    }
}

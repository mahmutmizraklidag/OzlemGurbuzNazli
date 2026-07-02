using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OzlemGurbuzNazli.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceFaqRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ServiceId",
                table: "Faqs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Faqs_ServiceId",
                table: "Faqs",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Faqs_Services_ServiceId",
                table: "Faqs",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Faqs_Services_ServiceId",
                table: "Faqs");

            migrationBuilder.DropIndex(
                name: "IX_Faqs_ServiceId",
                table: "Faqs");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "Faqs");
        }
    }
}

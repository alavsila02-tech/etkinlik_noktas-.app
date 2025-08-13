using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace etkinlikuygulaması.Migrations
{
    /// <inheritdoc />
    public partial class Katilim_Etkinlik : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Telefon",
                table: "Katılımlar");

            migrationBuilder.CreateIndex(
                name: "IX_Katılımlar_EtkinlikId",
                table: "Katılımlar",
                column: "EtkinlikId");

            migrationBuilder.AddForeignKey(
                name: "FK_Katılımlar_Etkinlikler_EtkinlikId",
                table: "Katılımlar",
                column: "EtkinlikId",
                principalTable: "Etkinlikler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Katılımlar_Etkinlikler_EtkinlikId",
                table: "Katılımlar");

            migrationBuilder.DropIndex(
                name: "IX_Katılımlar_EtkinlikId",
                table: "Katılımlar");

            migrationBuilder.AddColumn<string>(
                name: "Telefon",
                table: "Katılımlar",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}

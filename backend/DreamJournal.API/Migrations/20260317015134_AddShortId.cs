using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamJournal.API.Migrations
{
    /// <inheritdoc />
    public partial class AddShortId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShortId",
                table: "Dreams",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Dreams_ShortId",
                table: "Dreams",
                column: "ShortId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Dreams_ShortId",
                table: "Dreams");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "Dreams");
        }
    }
}

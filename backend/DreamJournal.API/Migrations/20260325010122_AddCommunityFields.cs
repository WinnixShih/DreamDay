using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamJournal.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Dreams",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ResonanceCount",
                table: "Dreams",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string[]>(
                name: "Tags",
                table: "Dreams",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Dreams");

            migrationBuilder.DropColumn(
                name: "ResonanceCount",
                table: "Dreams");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "Dreams");
        }
    }
}

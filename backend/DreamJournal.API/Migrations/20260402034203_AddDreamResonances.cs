using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamJournal.API.Migrations
{
    /// <inheritdoc />
    public partial class AddDreamResonances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DreamResonances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(21)", maxLength: 21, nullable: false),
                    DreamShortId = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DreamResonances", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DreamResonances_UserId_DreamShortId",
                table: "DreamResonances",
                columns: new[] { "UserId", "DreamShortId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DreamResonances");
        }
    }
}

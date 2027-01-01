using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Venues.Migrations;

/// <inheritdoc />
public partial class _20270101185834_AddImportState : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "import_state",
            columns: table => new
            {
                key = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                file_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                imported_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_import_state", x => x.key);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "import_state");
    }
}

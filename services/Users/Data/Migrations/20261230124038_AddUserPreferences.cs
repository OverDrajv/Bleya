using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Users.Data.Migrations;

/// <inheritdoc />
public partial class _20261230124038_AddUserPreferences : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "UserPreferences",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                StartingAddress = table.Column<string>(type: "text", nullable: true),
                StartingLatitude = table.Column<double>(type: "double precision", nullable: true),
                StartingLongitude = table.Column<double>(type: "double precision", nullable: true),
                MaxBudgetRsd = table.Column<int>(type: "integer", nullable: true),
                TransportationMethod = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserPreferences", x => x.UserId);
                table.ForeignKey(
                    name: "FK_UserPreferences_UserProfiles_UserId",
                    column: x => x.UserId,
                    principalTable: "UserProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "UserPreferences");
    }
}

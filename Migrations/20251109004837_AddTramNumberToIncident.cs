using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Курсач.Migrations
{
    /// <inheritdoc />
    public partial class AddTramNumberToIncident : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "Incidents");

            migrationBuilder.RenameColumn(
                name: "IncidentDateTime",
                table: "Incidents",
                newName: "Criticality");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Criticality",
                table: "Incidents",
                newName: "IncidentDateTime");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Incidents",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}

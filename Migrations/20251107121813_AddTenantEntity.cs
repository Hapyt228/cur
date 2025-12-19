using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Курсач.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Tenants",
                newName: "TenantName");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Tenants",
                newName: "Notes");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Tenants",
                newName: "ContactInfo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TenantName",
                table: "Tenants",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Notes",
                table: "Tenants",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "ContactInfo",
                table: "Tenants",
                newName: "Email");
        }
    }
}

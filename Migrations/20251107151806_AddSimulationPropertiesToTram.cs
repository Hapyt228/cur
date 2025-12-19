using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Курсач.Migrations
{
    public partial class AddSimulationPropertiesToTram : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "Speed",
                table: "Trams",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Trams",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Trams",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ModelName",
                table: "Trams",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RouteModelId",
                table: "Trams",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Trams",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TramNumber",
                table: "Trams",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Trams_RouteModelId",
                table: "Trams",
                column: "RouteModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Trams_TenantId",
                table: "Trams",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trams_Routes_RouteModelId",
                table: "Trams",
                column: "RouteModelId",
                principalTable: "Routes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Trams_Tenants_TenantId",
                table: "Trams",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trams_Routes_RouteModelId",
                table: "Trams");

            migrationBuilder.DropForeignKey(
                name: "FK_Trams_Tenants_TenantId",
                table: "Trams");

            migrationBuilder.DropIndex(
                name: "IX_Trams_RouteModelId",
                table: "Trams");

            migrationBuilder.DropIndex(
                name: "IX_Trams_TenantId",
                table: "Trams");

            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Trams");

            migrationBuilder.DropColumn(
                name: "ModelName",
                table: "Trams");

            migrationBuilder.DropColumn(
                name: "RouteModelId",
                table: "Trams");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Trams");

            migrationBuilder.DropColumn(
                name: "TramNumber",
                table: "Trams");

            migrationBuilder.AlterColumn<int>(
                name: "Speed",
                table: "Trams",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "Trams",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);
        }
    }
}

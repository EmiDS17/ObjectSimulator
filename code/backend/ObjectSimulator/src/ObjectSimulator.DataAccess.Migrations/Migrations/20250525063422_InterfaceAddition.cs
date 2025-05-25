using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations;

/// <inheritdoc />
public partial class InterfaceAddition : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ClassInterface",
            columns: table => new
            {
                ClassId = table.Column<int>(type: "int", nullable: false),
                InterfacesId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClassInterface", x => new { x.ClassId, x.InterfacesId });
                table.ForeignKey(
                    name: "FK_ClassInterface_SimulatedTypes_ClassId",
                    column: x => x.ClassId,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_ClassInterface_SimulatedTypes_InterfacesId",
                    column: x => x.InterfacesId,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ClassInterface_InterfacesId",
            table: "ClassInterface",
            column: "InterfacesId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ClassInterface");
    }
}

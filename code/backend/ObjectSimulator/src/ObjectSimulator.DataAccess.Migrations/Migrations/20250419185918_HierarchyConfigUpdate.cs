using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations;

/// <inheritdoc />
public partial class HierarchyConfigUpdate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SimulatedAttributes_Classes_ClassId",
            table: "SimulatedAttributes");

        migrationBuilder.DropTable(
            name: "Classes");

        migrationBuilder.AddColumn<int>(
            name: "BaseClassId",
            table: "SimulatedTypes",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Discriminator",
            table: "SimulatedTypes",
            type: "nvarchar(13)",
            maxLength: 13,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<bool>(
            name: "IsAbstract",
            table: "SimulatedTypes",
            type: "bit",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsSealed",
            table: "SimulatedTypes",
            type: "bit",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_SimulatedTypes_BaseClassId",
            table: "SimulatedTypes",
            column: "BaseClassId");

        migrationBuilder.AddForeignKey(
            name: "FK_SimulatedAttributes_SimulatedTypes_ClassId",
            table: "SimulatedAttributes",
            column: "ClassId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_SimulatedTypes_SimulatedTypes_BaseClassId",
            table: "SimulatedTypes",
            column: "BaseClassId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SimulatedAttributes_SimulatedTypes_ClassId",
            table: "SimulatedAttributes");

        migrationBuilder.DropForeignKey(
            name: "FK_SimulatedTypes_SimulatedTypes_BaseClassId",
            table: "SimulatedTypes");

        migrationBuilder.DropIndex(
            name: "IX_SimulatedTypes_BaseClassId",
            table: "SimulatedTypes");

        migrationBuilder.DropColumn(
            name: "BaseClassId",
            table: "SimulatedTypes");

        migrationBuilder.DropColumn(
            name: "Discriminator",
            table: "SimulatedTypes");

        migrationBuilder.DropColumn(
            name: "IsAbstract",
            table: "SimulatedTypes");

        migrationBuilder.DropColumn(
            name: "IsSealed",
            table: "SimulatedTypes");

        migrationBuilder.CreateTable(
            name: "Classes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                BaseClassId = table.Column<int>(type: "int", nullable: true),
                IsAbstract = table.Column<bool>(type: "bit", nullable: false),
                IsSealed = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Classes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Classes_Classes_BaseClassId",
                    column: x => x.BaseClassId,
                    principalTable: "Classes",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Classes_SimulatedTypes_Id",
                    column: x => x.Id,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Classes_BaseClassId",
            table: "Classes",
            column: "BaseClassId");

        migrationBuilder.AddForeignKey(
            name: "FK_SimulatedAttributes_Classes_ClassId",
            table: "SimulatedAttributes",
            column: "ClassId",
            principalTable: "Classes",
            principalColumn: "Id");
    }
}

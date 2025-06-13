using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations;
/// <inheritdoc />
public partial class ParameterInstanceAddition : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Parameters_SimulatedTypes_SimulatedTypeId",
            table: "Parameters");

        migrationBuilder.RenameColumn(
            name: "SimulatedTypeId",
            table: "Parameters",
            newName: "ReferenceTypeId");

        migrationBuilder.RenameIndex(
            name: "IX_Parameters_SimulatedTypeId",
            table: "Parameters",
            newName: "IX_Parameters_ReferenceTypeId");

        migrationBuilder.CreateTable(
            name: "ParameterInstances",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ParameterName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InstanceTypeId = table.Column<int>(type: "int", nullable: false),
                InnerMethodLinkId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ParameterInstances", x => x.Id);
                table.ForeignKey(
                    name: "FK_ParameterInstances_InnerMethodLink_InnerMethodLinkId",
                    column: x => x.InnerMethodLinkId,
                    principalTable: "InnerMethodLink",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_ParameterInstances_SimulatedTypes_InstanceTypeId",
                    column: x => x.InstanceTypeId,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ParameterInstances_InnerMethodLinkId",
            table: "ParameterInstances",
            column: "InnerMethodLinkId");

        migrationBuilder.CreateIndex(
            name: "IX_ParameterInstances_InstanceTypeId",
            table: "ParameterInstances",
            column: "InstanceTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_Parameters_SimulatedTypes_ReferenceTypeId",
            table: "Parameters",
            column: "ReferenceTypeId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Parameters_SimulatedTypes_ReferenceTypeId",
            table: "Parameters");

        migrationBuilder.DropTable(
            name: "ParameterInstances");

        migrationBuilder.RenameColumn(
            name: "ReferenceTypeId",
            table: "Parameters",
            newName: "SimulatedTypeId");

        migrationBuilder.RenameIndex(
            name: "IX_Parameters_ReferenceTypeId",
            table: "Parameters",
            newName: "IX_Parameters_SimulatedTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_Parameters_SimulatedTypes_SimulatedTypeId",
            table: "Parameters",
            column: "SimulatedTypeId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}

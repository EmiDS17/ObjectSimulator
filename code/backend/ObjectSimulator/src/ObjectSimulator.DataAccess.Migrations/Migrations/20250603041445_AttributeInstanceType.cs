using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations;

/// <inheritdoc />
public partial class AttributeInstanceType : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SimulatedAttributes_SimulatedTypes_SimulatedTypeId",
            table: "SimulatedAttributes");

        migrationBuilder.RenameColumn(
            name: "SimulatedTypeId",
            table: "SimulatedAttributes",
            newName: "ReferenceTypeId");

        migrationBuilder.RenameIndex(
            name: "IX_SimulatedAttributes_SimulatedTypeId",
            table: "SimulatedAttributes",
            newName: "IX_SimulatedAttributes_ReferenceTypeId");

        migrationBuilder.AddColumn<int>(
            name: "InstanceTypeId",
            table: "SimulatedAttributes",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_SimulatedAttributes_InstanceTypeId",
            table: "SimulatedAttributes",
            column: "InstanceTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_SimulatedAttributes_SimulatedTypes_InstanceTypeId",
            table: "SimulatedAttributes",
            column: "InstanceTypeId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SimulatedAttributes_SimulatedTypes_ReferenceTypeId",
            table: "SimulatedAttributes",
            column: "ReferenceTypeId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SimulatedAttributes_SimulatedTypes_InstanceTypeId",
            table: "SimulatedAttributes");

        migrationBuilder.DropForeignKey(
            name: "FK_SimulatedAttributes_SimulatedTypes_ReferenceTypeId",
            table: "SimulatedAttributes");

        migrationBuilder.DropIndex(
            name: "IX_SimulatedAttributes_InstanceTypeId",
            table: "SimulatedAttributes");

        migrationBuilder.DropColumn(
            name: "InstanceTypeId",
            table: "SimulatedAttributes");

        migrationBuilder.RenameColumn(
            name: "ReferenceTypeId",
            table: "SimulatedAttributes",
            newName: "SimulatedTypeId");

        migrationBuilder.RenameIndex(
            name: "IX_SimulatedAttributes_ReferenceTypeId",
            table: "SimulatedAttributes",
            newName: "IX_SimulatedAttributes_SimulatedTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_SimulatedAttributes_SimulatedTypes_SimulatedTypeId",
            table: "SimulatedAttributes",
            column: "SimulatedTypeId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations;

/// <inheritdoc />
public partial class NewDbSetAndFKs : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_InnerMethodLink_Methods_InnerMethodId",
            table: "InnerMethodLink");

        migrationBuilder.DropForeignKey(
            name: "FK_Methods_Accesses_AccessTypeId",
            table: "Methods");

        migrationBuilder.DropForeignKey(
            name: "FK_Methods_SimulatedTypes_SimulatedTypeId",
            table: "Methods");

        migrationBuilder.RenameColumn(
            name: "SimulatedTypeId",
            table: "Methods",
            newName: "DeclaringTypeId");

        migrationBuilder.RenameIndex(
            name: "IX_Methods_SimulatedTypeId",
            table: "Methods",
            newName: "IX_Methods_DeclaringTypeId");

        migrationBuilder.AddColumn<bool>(
            name: "IsAbstract",
            table: "Methods",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsSealed",
            table: "Methods",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Name",
            table: "Methods",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "MethodId",
            table: "InnerMethodLink",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_InnerMethodLink_MethodId",
            table: "InnerMethodLink",
            column: "MethodId");

        migrationBuilder.AddForeignKey(
            name: "FK_InnerMethodLink_Methods_InnerMethodId",
            table: "InnerMethodLink",
            column: "InnerMethodId",
            principalTable: "Methods",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_InnerMethodLink_Methods_MethodId",
            table: "InnerMethodLink",
            column: "MethodId",
            principalTable: "Methods",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Methods_Accesses_AccessTypeId",
            table: "Methods",
            column: "AccessTypeId",
            principalTable: "Accesses",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Methods_SimulatedTypes_DeclaringTypeId",
            table: "Methods",
            column: "DeclaringTypeId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_InnerMethodLink_Methods_InnerMethodId",
            table: "InnerMethodLink");

        migrationBuilder.DropForeignKey(
            name: "FK_InnerMethodLink_Methods_MethodId",
            table: "InnerMethodLink");

        migrationBuilder.DropForeignKey(
            name: "FK_Methods_Accesses_AccessTypeId",
            table: "Methods");

        migrationBuilder.DropForeignKey(
            name: "FK_Methods_SimulatedTypes_DeclaringTypeId",
            table: "Methods");

        migrationBuilder.DropIndex(
            name: "IX_InnerMethodLink_MethodId",
            table: "InnerMethodLink");

        migrationBuilder.DropColumn(
            name: "IsAbstract",
            table: "Methods");

        migrationBuilder.DropColumn(
            name: "IsSealed",
            table: "Methods");

        migrationBuilder.DropColumn(
            name: "Name",
            table: "Methods");

        migrationBuilder.DropColumn(
            name: "MethodId",
            table: "InnerMethodLink");

        migrationBuilder.RenameColumn(
            name: "DeclaringTypeId",
            table: "Methods",
            newName: "SimulatedTypeId");

        migrationBuilder.RenameIndex(
            name: "IX_Methods_DeclaringTypeId",
            table: "Methods",
            newName: "IX_Methods_SimulatedTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_InnerMethodLink_Methods_InnerMethodId",
            table: "InnerMethodLink",
            column: "InnerMethodId",
            principalTable: "Methods",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Methods_Accesses_AccessTypeId",
            table: "Methods",
            column: "AccessTypeId",
            principalTable: "Accesses",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Methods_SimulatedTypes_SimulatedTypeId",
            table: "Methods",
            column: "SimulatedTypeId",
            principalTable: "SimulatedTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}

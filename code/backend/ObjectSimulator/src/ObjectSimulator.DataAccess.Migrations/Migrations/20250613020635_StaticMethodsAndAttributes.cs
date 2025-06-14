using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations;

/// <inheritdoc />
public partial class StaticMethodsAndAttributes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsStatic",
            table: "SimulatedAttributes",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsStatic",
            table: "Methods",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.UpdateData(
            table: "Methods",
            keyColumn: "Id",
            keyValue: 1,
            column: "IsStatic",
            value: false);

        migrationBuilder.UpdateData(
            table: "Methods",
            keyColumn: "Id",
            keyValue: 2,
            column: "IsStatic",
            value: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsStatic",
            table: "SimulatedAttributes");

        migrationBuilder.DropColumn(
            name: "IsStatic",
            table: "Methods");
    }
}

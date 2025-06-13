using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations;

/// <inheritdoc />
public partial class VirtualAndOverrideMethods : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsOverride",
            table: "Methods",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsVirtual",
            table: "Methods",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.UpdateData(
            table: "Methods",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "IsOverride", "IsVirtual" },
            values: new object[] { false, false });

        migrationBuilder.UpdateData(
            table: "Methods",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "IsOverride", "IsVirtual" },
            values: new object[] { false, false });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsOverride",
            table: "Methods");

        migrationBuilder.DropColumn(
            name: "IsVirtual",
            table: "Methods");
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations;

/// <inheritdoc />
public partial class VoidTypeSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "SimulatedTypes",
            columns: new[] { "Id", "Discriminator", "Name", "NamespaceId" },
            values: new object[] { 5, "SimulatedType", "void", 1 });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "SimulatedTypes",
            keyColumn: "Id",
            keyValue: 5);
    }
}

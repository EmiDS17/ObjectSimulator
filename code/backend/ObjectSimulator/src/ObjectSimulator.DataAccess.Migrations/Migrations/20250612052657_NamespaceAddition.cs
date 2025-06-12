using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations;

/// <inheritdoc />
public partial class NamespaceAddition : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "NamespaceId",
            table: "SimulatedTypes",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "Namespaces",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ParentId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Namespaces", x => x.Id);
                table.ForeignKey(
                    name: "FK_Namespaces_Namespaces_ParentId",
                    column: x => x.ParentId,
                    principalTable: "Namespaces",
                    principalColumn: "Id");
            });

        migrationBuilder.InsertData(
            table: "Namespaces",
            columns: new[] { "Id", "Name", "ParentId" },
            values: new object[] { 1, "System", null });

        migrationBuilder.UpdateData(
            table: "SimulatedTypes",
            keyColumn: "Id",
            keyValue: 1,
            column: "NamespaceId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "SimulatedTypes",
            keyColumn: "Id",
            keyValue: 2,
            column: "NamespaceId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "SimulatedTypes",
            keyColumn: "Id",
            keyValue: 3,
            column: "NamespaceId",
            value: 1);

        migrationBuilder.UpdateData(
            table: "SimulatedTypes",
            keyColumn: "Id",
            keyValue: 4,
            column: "NamespaceId",
            value: 1);

        migrationBuilder.CreateIndex(
            name: "IX_SimulatedTypes_NamespaceId",
            table: "SimulatedTypes",
            column: "NamespaceId");

        migrationBuilder.CreateIndex(
            name: "IX_Namespaces_ParentId",
            table: "Namespaces",
            column: "ParentId");

        migrationBuilder.AddForeignKey(
            name: "FK_SimulatedTypes_Namespaces_NamespaceId",
            table: "SimulatedTypes",
            column: "NamespaceId",
            principalTable: "Namespaces",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SimulatedTypes_Namespaces_NamespaceId",
            table: "SimulatedTypes");

        migrationBuilder.DropTable(
            name: "Namespaces");

        migrationBuilder.DropIndex(
            name: "IX_SimulatedTypes_NamespaceId",
            table: "SimulatedTypes");

        migrationBuilder.DropColumn(
            name: "NamespaceId",
            table: "SimulatedTypes");
    }
}

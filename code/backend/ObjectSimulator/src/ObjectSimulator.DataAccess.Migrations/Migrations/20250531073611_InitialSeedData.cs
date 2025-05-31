using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ObjectSimulator.DataAccess.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Accesses",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "public" },
                    { 2, "private" },
                    { 3, "protected" }
                });

            migrationBuilder.InsertData(
                table: "SimulatedTypes",
                columns: new[] { "Id", "Discriminator", "Name" },
                values: new object[,]
                {
                    { 1, "SimulatedType", "int" },
                    { 2, "SimulatedType", "string" },
                    { 3, "SimulatedType", "bool" }
                });

            migrationBuilder.InsertData(
                table: "SimulatedTypes",
                columns: new[] { "Id", "BaseClassId", "Discriminator", "IsAbstract", "IsSealed", "Name" },
                values: new object[] { 4, null, "Class", false, false, "Object" });

            migrationBuilder.InsertData(
                table: "Methods",
                columns: new[] { "Id", "AccessTypeId", "DeclaringTypeId", "Discriminator", "IsAbstract", "IsSealed", "Name", "ReturnTypeId" },
                values: new object[,]
                {
                    { 1, 1, 4, "CompositeMethod", false, false, "ToString", 2 },
                    { 2, 1, 4, "CompositeMethod", false, false, "Equals", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Accesses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Accesses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Methods",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Methods",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SimulatedTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Accesses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SimulatedTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SimulatedTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SimulatedTypes",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}

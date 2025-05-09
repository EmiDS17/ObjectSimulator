using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations;

/// <inheritdoc />
public partial class InitialCreation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Accesses",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Accesses", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SimulatedTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SimulatedTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Classes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                IsAbstract = table.Column<bool>(type: "bit", nullable: false),
                IsSealed = table.Column<bool>(type: "bit", nullable: false),
                BaseClassId = table.Column<int>(type: "int", nullable: true)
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

        migrationBuilder.CreateTable(
            name: "Methods",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReturnTypeId = table.Column<int>(type: "int", nullable: false),
                AccessTypeId = table.Column<int>(type: "int", nullable: false),
                SimulatedTypeId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Methods", x => x.Id);
                table.ForeignKey(
                    name: "FK_Methods_Accesses_AccessTypeId",
                    column: x => x.AccessTypeId,
                    principalTable: "Accesses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Methods_SimulatedTypes_ReturnTypeId",
                    column: x => x.ReturnTypeId,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Methods_SimulatedTypes_SimulatedTypeId",
                    column: x => x.SimulatedTypeId,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SimulatedAttributes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SimulatedTypeId = table.Column<int>(type: "int", nullable: false),
                AccessTypeId = table.Column<int>(type: "int", nullable: false),
                ClassId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SimulatedAttributes", x => x.Id);
                table.ForeignKey(
                    name: "FK_SimulatedAttributes_Accesses_AccessTypeId",
                    column: x => x.AccessTypeId,
                    principalTable: "Accesses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SimulatedAttributes_Classes_ClassId",
                    column: x => x.ClassId,
                    principalTable: "Classes",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_SimulatedAttributes_SimulatedTypes_SimulatedTypeId",
                    column: x => x.SimulatedTypeId,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CompositeMethods",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CompositeMethods", x => x.Id);
                table.ForeignKey(
                    name: "FK_CompositeMethods_Methods_Id",
                    column: x => x.Id,
                    principalTable: "Methods",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InnerMethodLink",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InnerMethodId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InnerMethodLink", x => x.Id);
                table.ForeignKey(
                    name: "FK_InnerMethodLink_Methods_InnerMethodId",
                    column: x => x.InnerMethodId,
                    principalTable: "Methods",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LocalVariables",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SimulatedTypeId = table.Column<int>(type: "int", nullable: false),
                MethodId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LocalVariables", x => x.Id);
                table.ForeignKey(
                    name: "FK_LocalVariables_Methods_MethodId",
                    column: x => x.MethodId,
                    principalTable: "Methods",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_LocalVariables_SimulatedTypes_SimulatedTypeId",
                    column: x => x.SimulatedTypeId,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Parameters",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SimulatedTypeId = table.Column<int>(type: "int", nullable: false),
                MethodId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Parameters", x => x.Id);
                table.ForeignKey(
                    name: "FK_Parameters_Methods_MethodId",
                    column: x => x.MethodId,
                    principalTable: "Methods",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Parameters_SimulatedTypes_SimulatedTypeId",
                    column: x => x.SimulatedTypeId,
                    principalTable: "SimulatedTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Classes_BaseClassId",
            table: "Classes",
            column: "BaseClassId");

        migrationBuilder.CreateIndex(
            name: "IX_InnerMethodLink_InnerMethodId",
            table: "InnerMethodLink",
            column: "InnerMethodId");

        migrationBuilder.CreateIndex(
            name: "IX_LocalVariables_MethodId",
            table: "LocalVariables",
            column: "MethodId");

        migrationBuilder.CreateIndex(
            name: "IX_LocalVariables_SimulatedTypeId",
            table: "LocalVariables",
            column: "SimulatedTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Methods_AccessTypeId",
            table: "Methods",
            column: "AccessTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Methods_ReturnTypeId",
            table: "Methods",
            column: "ReturnTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Methods_SimulatedTypeId",
            table: "Methods",
            column: "SimulatedTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Parameters_MethodId",
            table: "Parameters",
            column: "MethodId");

        migrationBuilder.CreateIndex(
            name: "IX_Parameters_SimulatedTypeId",
            table: "Parameters",
            column: "SimulatedTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_SimulatedAttributes_AccessTypeId",
            table: "SimulatedAttributes",
            column: "AccessTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_SimulatedAttributes_ClassId",
            table: "SimulatedAttributes",
            column: "ClassId");

        migrationBuilder.CreateIndex(
            name: "IX_SimulatedAttributes_SimulatedTypeId",
            table: "SimulatedAttributes",
            column: "SimulatedTypeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CompositeMethods");

        migrationBuilder.DropTable(
            name: "InnerMethodLink");

        migrationBuilder.DropTable(
            name: "LocalVariables");

        migrationBuilder.DropTable(
            name: "Parameters");

        migrationBuilder.DropTable(
            name: "SimulatedAttributes");

        migrationBuilder.DropTable(
            name: "Methods");

        migrationBuilder.DropTable(
            name: "Classes");

        migrationBuilder.DropTable(
            name: "Accesses");

        migrationBuilder.DropTable(
            name: "SimulatedTypes");
    }
}

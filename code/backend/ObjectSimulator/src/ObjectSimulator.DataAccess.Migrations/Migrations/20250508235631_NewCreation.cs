using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class NewCreation : Migration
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
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    IsAbstract = table.Column<bool>(type: "bit", nullable: true),
                    IsSealed = table.Column<bool>(type: "bit", nullable: true),
                    BaseClassId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SimulatedTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SimulatedTypes_SimulatedTypes_BaseClassId",
                        column: x => x.BaseClassId,
                        principalTable: "SimulatedTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Methods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAbstract = table.Column<bool>(type: "bit", nullable: false),
                    IsSealed = table.Column<bool>(type: "bit", nullable: false),
                    ReturnTypeId = table.Column<int>(type: "int", nullable: false),
                    AccessTypeId = table.Column<int>(type: "int", nullable: false),
                    DeclaringTypeId = table.Column<int>(type: "int", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Methods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Methods_Accesses_AccessTypeId",
                        column: x => x.AccessTypeId,
                        principalTable: "Accesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Methods_SimulatedTypes_DeclaringTypeId",
                        column: x => x.DeclaringTypeId,
                        principalTable: "SimulatedTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Methods_SimulatedTypes_ReturnTypeId",
                        column: x => x.ReturnTypeId,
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
                        name: "FK_SimulatedAttributes_SimulatedTypes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "SimulatedTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SimulatedAttributes_SimulatedTypes_SimulatedTypeId",
                        column: x => x.SimulatedTypeId,
                        principalTable: "SimulatedTypes",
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
                    InnerMethodId = table.Column<int>(type: "int", nullable: false),
                    MethodId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InnerMethodLink", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InnerMethodLink_Methods_InnerMethodId",
                        column: x => x.InnerMethodId,
                        principalTable: "Methods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InnerMethodLink_Methods_MethodId",
                        column: x => x.MethodId,
                        principalTable: "Methods",
                        principalColumn: "Id");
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
                name: "IX_InnerMethodLink_InnerMethodId",
                table: "InnerMethodLink",
                column: "InnerMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_InnerMethodLink_MethodId",
                table: "InnerMethodLink",
                column: "MethodId");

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
                name: "IX_Methods_DeclaringTypeId",
                table: "Methods",
                column: "DeclaringTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Methods_ReturnTypeId",
                table: "Methods",
                column: "ReturnTypeId");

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

            migrationBuilder.CreateIndex(
                name: "IX_SimulatedTypes_BaseClassId",
                table: "SimulatedTypes",
                column: "BaseClassId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "Accesses");

            migrationBuilder.DropTable(
                name: "SimulatedTypes");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class LocalVariableInstanceType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocalVariables_SimulatedTypes_SimulatedTypeId",
                table: "LocalVariables");

            migrationBuilder.RenameColumn(
                name: "SimulatedTypeId",
                table: "LocalVariables",
                newName: "ReferenceTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_LocalVariables_SimulatedTypeId",
                table: "LocalVariables",
                newName: "IX_LocalVariables_ReferenceTypeId");

            migrationBuilder.AddColumn<int>(
                name: "InstanceTypeId",
                table: "LocalVariables",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_LocalVariables_InstanceTypeId",
                table: "LocalVariables",
                column: "InstanceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LocalVariables_SimulatedTypes_InstanceTypeId",
                table: "LocalVariables",
                column: "InstanceTypeId",
                principalTable: "SimulatedTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LocalVariables_SimulatedTypes_ReferenceTypeId",
                table: "LocalVariables",
                column: "ReferenceTypeId",
                principalTable: "SimulatedTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocalVariables_SimulatedTypes_InstanceTypeId",
                table: "LocalVariables");

            migrationBuilder.DropForeignKey(
                name: "FK_LocalVariables_SimulatedTypes_ReferenceTypeId",
                table: "LocalVariables");

            migrationBuilder.DropIndex(
                name: "IX_LocalVariables_InstanceTypeId",
                table: "LocalVariables");

            migrationBuilder.DropColumn(
                name: "InstanceTypeId",
                table: "LocalVariables");

            migrationBuilder.RenameColumn(
                name: "ReferenceTypeId",
                table: "LocalVariables",
                newName: "SimulatedTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_LocalVariables_ReferenceTypeId",
                table: "LocalVariables",
                newName: "IX_LocalVariables_SimulatedTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LocalVariables_SimulatedTypes_SimulatedTypeId",
                table: "LocalVariables",
                column: "SimulatedTypeId",
                principalTable: "SimulatedTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

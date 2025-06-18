using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ObjectSimulator.DataAccess.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class ParameterInstanceCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParameterInstances_InnerMethodLink_InnerMethodLinkId",
                table: "ParameterInstances");

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterInstances_InnerMethodLink_InnerMethodLinkId",
                table: "ParameterInstances",
                column: "InnerMethodLinkId",
                principalTable: "InnerMethodLink",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParameterInstances_InnerMethodLink_InnerMethodLinkId",
                table: "ParameterInstances");

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterInstances_InnerMethodLink_InnerMethodLinkId",
                table: "ParameterInstances",
                column: "InnerMethodLinkId",
                principalTable: "InnerMethodLink",
                principalColumn: "Id");
        }
    }
}

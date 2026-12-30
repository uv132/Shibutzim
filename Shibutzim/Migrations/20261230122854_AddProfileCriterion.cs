using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shibutzim.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileCriterion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MinProfile",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Profile",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinProfile",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "Profile",
                table: "Candidates");
        }
    }
}

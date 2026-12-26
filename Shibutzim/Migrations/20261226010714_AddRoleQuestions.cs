using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shibutzim.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoleQuestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MilitaryRoleId = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AskerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAnonymous = table.Column<bool>(type: "bit", nullable: false),
                    AnswerText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleQuestions_MilitaryRoles_MilitaryRoleId",
                        column: x => x.MilitaryRoleId,
                        principalTable: "MilitaryRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoleQuestions_MilitaryRoleId",
                table: "RoleQuestions",
                column: "MilitaryRoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoleQuestions");
        }
    }
}

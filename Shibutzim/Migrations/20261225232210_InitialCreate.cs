using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shibutzim.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Corps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Corps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Keywords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Word = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Keywords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MilitaryRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinDapar = table.Column<int>(type: "int", nullable: false),
                    MinYomHameaScore = table.Column<int>(type: "int", nullable: false),
                    CorpsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MilitaryRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MilitaryRoles_Corps_CorpsId",
                        column: x => x.CorpsId,
                        principalTable: "Corps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Candidates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dapar = table.Column<int>(type: "int", nullable: false),
                    YomHameaScore = table.Column<int>(type: "int", nullable: false),
                    FavoriteRoleId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candidates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Candidates_MilitaryRoles_FavoriteRoleId",
                        column: x => x.FavoriteRoleId,
                        principalTable: "MilitaryRoles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "KeywordMilitaryRole",
                columns: table => new
                {
                    KeywordsId = table.Column<int>(type: "int", nullable: false),
                    RolesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeywordMilitaryRole", x => new { x.KeywordsId, x.RolesId });
                    table.ForeignKey(
                        name: "FK_KeywordMilitaryRole_Keywords_KeywordsId",
                        column: x => x.KeywordsId,
                        principalTable: "Keywords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KeywordMilitaryRole_MilitaryRoles_RolesId",
                        column: x => x.RolesId,
                        principalTable: "MilitaryRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_FavoriteRoleId",
                table: "Candidates",
                column: "FavoriteRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_KeywordMilitaryRole_RolesId",
                table: "KeywordMilitaryRole",
                column: "RolesId");

            migrationBuilder.CreateIndex(
                name: "IX_MilitaryRoles_CorpsId",
                table: "MilitaryRoles",
                column: "CorpsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Candidates");

            migrationBuilder.DropTable(
                name: "KeywordMilitaryRole");

            migrationBuilder.DropTable(
                name: "Keywords");

            migrationBuilder.DropTable(
                name: "MilitaryRoles");

            migrationBuilder.DropTable(
                name: "Corps");
        }
    }
}

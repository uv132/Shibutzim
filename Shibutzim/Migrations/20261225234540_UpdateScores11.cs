using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shibutzim.Migrations
{
    /// <inheritdoc />
    public partial class UpdateScores11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidates_MilitaryRoles_FavoriteRoleId",
                table: "Candidates");

            migrationBuilder.DropIndex(
                name: "IX_Candidates_FavoriteRoleId",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "FavoriteRoleId",
                table: "Candidates");

            migrationBuilder.RenameColumn(
                name: "MinYomHameaScore",
                table: "MilitaryRoles",
                newName: "MinTechnicalActionScore");

            migrationBuilder.RenameColumn(
                name: "YomHameaScore",
                table: "Candidates",
                newName: "TechnicalActionScore");

            migrationBuilder.AddColumn<int>(
                name: "MinCommandScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinFrameworkBehaviorScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinInfoProcessingScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinInstructionScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinManagementOrgScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinMaturityScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinPeopleCareScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinPersistenceScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinSpatialPerceptionScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinTeamworkScore",
                table: "MilitaryRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CandidateId",
                table: "Keywords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CommandScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FrameworkBehaviorScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InfoProcessingScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InstructionScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ManagementOrgScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaturityScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PeopleCareScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PersistenceScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SpatialPerceptionScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamworkScore",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Keywords_CandidateId",
                table: "Keywords",
                column: "CandidateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Keywords_Candidates_CandidateId",
                table: "Keywords",
                column: "CandidateId",
                principalTable: "Candidates",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Keywords_Candidates_CandidateId",
                table: "Keywords");

            migrationBuilder.DropIndex(
                name: "IX_Keywords_CandidateId",
                table: "Keywords");

            migrationBuilder.DropColumn(
                name: "MinCommandScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinFrameworkBehaviorScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinInfoProcessingScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinInstructionScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinManagementOrgScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinMaturityScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinPeopleCareScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinPersistenceScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinSpatialPerceptionScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "MinTeamworkScore",
                table: "MilitaryRoles");

            migrationBuilder.DropColumn(
                name: "CandidateId",
                table: "Keywords");

            migrationBuilder.DropColumn(
                name: "CommandScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "FrameworkBehaviorScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "InfoProcessingScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "InstructionScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "ManagementOrgScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "MaturityScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "PeopleCareScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "PersistenceScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "SpatialPerceptionScore",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "TeamworkScore",
                table: "Candidates");

            migrationBuilder.RenameColumn(
                name: "MinTechnicalActionScore",
                table: "MilitaryRoles",
                newName: "MinYomHameaScore");

            migrationBuilder.RenameColumn(
                name: "TechnicalActionScore",
                table: "Candidates",
                newName: "YomHameaScore");

            migrationBuilder.AddColumn<int>(
                name: "FavoriteRoleId",
                table: "Candidates",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_FavoriteRoleId",
                table: "Candidates",
                column: "FavoriteRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidates_MilitaryRoles_FavoriteRoleId",
                table: "Candidates",
                column: "FavoriteRoleId",
                principalTable: "MilitaryRoles",
                principalColumn: "Id");
        }
    }
}

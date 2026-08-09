using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _.Migrations
{
    /// <inheritdoc />
    public partial class AddNavigationProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TemplateId1",
                table: "TemplateTasks",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId1",
                table: "Positions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InterviewId1",
                table: "InterviewParticipants",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InterviewId1",
                table: "InterviewEvaluations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId1",
                table: "Employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PositionId1",
                table: "Employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationSourceId",
                table: "Applications",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CandidateId1",
                table: "Applications",
                type: "uuid",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                columns: new[] { "DepartmentId1", "PositionId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "DepartmentId1",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_TemplateTasks_TemplateId1",
                table: "TemplateTasks",
                column: "TemplateId1");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_DepartmentId1",
                table: "Positions",
                column: "DepartmentId1");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewParticipants_InterviewId1",
                table: "InterviewParticipants",
                column: "InterviewId1");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewEvaluations_InterviewId1",
                table: "InterviewEvaluations",
                column: "InterviewId1");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId1",
                table: "Employees",
                column: "DepartmentId1");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_PositionId1",
                table: "Employees",
                column: "PositionId1");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_ApplicationSourceId",
                table: "Applications",
                column: "ApplicationSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_CandidateId1",
                table: "Applications",
                column: "CandidateId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_ApplicationSources_ApplicationSourceId",
                table: "Applications",
                column: "ApplicationSourceId",
                principalTable: "ApplicationSources",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Candidates_CandidateId1",
                table: "Applications",
                column: "CandidateId1",
                principalTable: "Candidates",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_DepartmentId1",
                table: "Employees",
                column: "DepartmentId1",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Positions_PositionId1",
                table: "Employees",
                column: "PositionId1",
                principalTable: "Positions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InterviewEvaluations_Interviews_InterviewId1",
                table: "InterviewEvaluations",
                column: "InterviewId1",
                principalTable: "Interviews",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InterviewParticipants_Interviews_InterviewId1",
                table: "InterviewParticipants",
                column: "InterviewId1",
                principalTable: "Interviews",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Positions_Departments_DepartmentId1",
                table: "Positions",
                column: "DepartmentId1",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TemplateTasks_Templates_TemplateId1",
                table: "TemplateTasks",
                column: "TemplateId1",
                principalTable: "Templates",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_ApplicationSources_ApplicationSourceId",
                table: "Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Candidates_CandidateId1",
                table: "Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_DepartmentId1",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Positions_PositionId1",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_InterviewEvaluations_Interviews_InterviewId1",
                table: "InterviewEvaluations");

            migrationBuilder.DropForeignKey(
                name: "FK_InterviewParticipants_Interviews_InterviewId1",
                table: "InterviewParticipants");

            migrationBuilder.DropForeignKey(
                name: "FK_Positions_Departments_DepartmentId1",
                table: "Positions");

            migrationBuilder.DropForeignKey(
                name: "FK_TemplateTasks_Templates_TemplateId1",
                table: "TemplateTasks");

            migrationBuilder.DropIndex(
                name: "IX_TemplateTasks_TemplateId1",
                table: "TemplateTasks");

            migrationBuilder.DropIndex(
                name: "IX_Positions_DepartmentId1",
                table: "Positions");

            migrationBuilder.DropIndex(
                name: "IX_InterviewParticipants_InterviewId1",
                table: "InterviewParticipants");

            migrationBuilder.DropIndex(
                name: "IX_InterviewEvaluations_InterviewId1",
                table: "InterviewEvaluations");

            migrationBuilder.DropIndex(
                name: "IX_Employees_DepartmentId1",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_PositionId1",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Applications_ApplicationSourceId",
                table: "Applications");

            migrationBuilder.DropIndex(
                name: "IX_Applications_CandidateId1",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "TemplateId1",
                table: "TemplateTasks");

            migrationBuilder.DropColumn(
                name: "DepartmentId1",
                table: "Positions");

            migrationBuilder.DropColumn(
                name: "InterviewId1",
                table: "InterviewParticipants");

            migrationBuilder.DropColumn(
                name: "InterviewId1",
                table: "InterviewEvaluations");

            migrationBuilder.DropColumn(
                name: "DepartmentId1",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PositionId1",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ApplicationSourceId",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "CandidateId1",
                table: "Applications");
        }
    }
}

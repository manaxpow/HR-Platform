using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _.Migrations
{
    /// <inheritdoc />
    public partial class AddRequirementStatusNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovalNotes",
                table: "RecruitmentRequirements",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosureNotes",
                table: "RecruitmentRequirements",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "RecruitmentRequirements",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovalNotes",
                table: "RecruitmentRequirements");

            migrationBuilder.DropColumn(
                name: "ClosureNotes",
                table: "RecruitmentRequirements");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "RecruitmentRequirements");
        }
    }
}

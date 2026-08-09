using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedDataWithHRAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Code", "CreatedAt", "Description", "IsActive", "ManagerId", "Name", "UpdatedAt" },
                values: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), "HR", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Human Resources", true, null, "HR Department", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "Code", "CreatedAt", "DepartmentId", "Description", "IsActive", "Title", "UpdatedAt" },
                values: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), "HRM", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("77777777-7777-7777-7777-777777777777"), "Human Resources Manager", true, "HR Manager", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "DepartmentId", "EmployeeCode", "EmploymentType", "FirstName", "HireDate", "LastName", "Phone", "PositionId", "Status", "UpdatedAt", "WorkEmail" },
                values: new object[] { new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("77777777-7777-7777-7777-777777777777"), "EMP002", "Full-Time", "Manager", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "HR", "0987654321", new Guid("88888888-8888-8888-8888-888888888888"), "Active", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "hr@system.local" });

            migrationBuilder.InsertData(
                table: "UserAccounts",
                columns: new[] { "Id", "AuthProvider", "CreatedAt", "Email", "EmployeeId", "IsActive", "LastLoginAt", "PasswordHash", "ProviderUserId", "RefreshToken", "RefreshTokenExpiryTime", "RoleId", "UpdatedAt", "Username" },
                values: new object[] { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Local", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "hr@system.local", new Guid("99999999-9999-9999-9999-999999999999"), true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "$2a$11$.4tMKGhPjw/nquX8naqfeuIdf7YSElDmlBqA5Quwouf9GhuIw2pei", "", null, null, new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "hr" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"));

            migrationBuilder.DeleteData(
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"));

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"));
        }
    }
}

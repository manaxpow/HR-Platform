using System;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

public static class DataSeeder
{
    public static void SeedData(this ModelBuilder modelBuilder)
    {
        // 1. Roles
        var adminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var userRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = adminRoleId,
                Name = "Admin",
                Description = "System Administrator",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            },
            new Role
            {
                Id = userRoleId,
                Name = "User",
                Description = "Regular User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            });

        // 2. Departments
        var itDepartmentId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        modelBuilder.Entity<Department>().HasData(
            new Department
            {
                Id = itDepartmentId,
                ManagerId = Guid.Empty,
                Name = "IT Department",
                Code = "IT",
                Description = "Information Technology",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            });

        // 3. Positions
        var adminPositionId = Guid.Parse("44444444-4444-4444-4444-444444444444");

        modelBuilder.Entity<Position>().HasData(
            new Position
            {
                Id = adminPositionId,
                DepartmentId = itDepartmentId,
                Title = "System Admin",
                Code = "SYSADMIN",
                Description = "System Administrator",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            });

        // 4. Employees
        var adminEmployeeId = Guid.Parse("55555555-5555-5555-5555-555555555555");

        modelBuilder.Entity<Employee>().HasData(
            new Employee
            {
                Id = adminEmployeeId,
                DepartmentId = itDepartmentId,
                PositionId = adminPositionId,
                EmployeeCode = "EMP001",
                FirstName = "Admin",
                LastName = "System",
                WorkEmail = "admin@system.local",
                Phone = "1234567890",
                HireDate = DateTime.UtcNow,
                EmploymentType = "Full-Time",
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            });

        // 5. UserAccounts
        var adminUserId = Guid.Parse("66666666-6666-6666-6666-666666666666");

        modelBuilder.Entity<UserAccount>().HasData(
            new UserAccount
            {
                Id = adminUserId,
                EmployeeId = adminEmployeeId,
                RoleId = adminRoleId,
                Username = "admin",
                Email = "admin@system.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                AuthProvider = "Local",
                ProviderUserId = string.Empty,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow,
            });
    }
}

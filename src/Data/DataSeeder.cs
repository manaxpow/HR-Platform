using System;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

public static class DataSeeder
{
    public static void SeedData(this ModelBuilder modelBuilder)
    {
        var staticDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // 1. Roles
        var adminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var hrRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = adminRoleId,
                Name = "Admin",
                Description = "System Administrator",
                IsActive = true,
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
            },
            new Role
            {
                Id = hrRoleId,
                Name = "HR",
                Description = "Human Resources",
                IsActive = true,
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
            });

        // 2. Departments
        var itDepartmentId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var hrDepartmentId = Guid.Parse("77777777-7777-7777-7777-777777777777");
        var adminEmployeeId = Guid.Parse("55555555-5555-5555-5555-555555555555");
        var hrEmployeeId = Guid.Parse("99999999-9999-9999-9999-999999999999");

        modelBuilder.Entity<Department>().HasData(
            new Department
            {
                Id = itDepartmentId,
                ManagerId = null,
                Name = "IT Department",
                Code = "IT",
                Description = "Information Technology",
                IsActive = true,
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
            },
            new Department
            {
                Id = hrDepartmentId,
                ManagerId = null,
                Name = "HR Department",
                Code = "HR",
                Description = "Human Resources",
                IsActive = true,
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
            });

        // 3. Positions
        var adminPositionId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var hrPositionId = Guid.Parse("88888888-8888-8888-8888-888888888888");

        modelBuilder.Entity<Position>().HasData(
            new Position
            {
                Id = adminPositionId,
                DepartmentId = itDepartmentId,
                Title = "System Admin",
                Code = "SYSADMIN",
                Description = "System Administrator",
                IsActive = true,
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
            },
            new Position
            {
                Id = hrPositionId,
                DepartmentId = hrDepartmentId,
                Title = "HR Manager",
                Code = "HRM",
                Description = "Human Resources Manager",
                IsActive = true,
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
            });

        // 4. Employees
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
                HireDate = staticDate,
                EmploymentType = "Full-Time",
                Status = "Active",
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
            },
            new Employee
            {
                Id = hrEmployeeId,
                DepartmentId = hrDepartmentId,
                PositionId = hrPositionId,
                EmployeeCode = "EMP002",
                FirstName = "Manager",
                LastName = "HR",
                WorkEmail = "hr@system.local",
                Phone = "0987654321",
                HireDate = staticDate,
                EmploymentType = "Full-Time",
                Status = "Active",
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
            });

        // 5. UserAccounts
        var adminUserId = Guid.Parse("66666666-6666-6666-6666-666666666666");
        var hrUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        modelBuilder.Entity<UserAccount>().HasData(
            new UserAccount
            {
                Id = adminUserId,
                EmployeeId = adminEmployeeId,
                RoleId = adminRoleId,
                Username = "admin",
                Email = "admin@system.local",
                PasswordHash = "$2a$11$.4tMKGhPjw/nquX8naqfeuIdf7YSElDmlBqA5Quwouf9GhuIw2pei", // "admin"
                AuthProvider = "Local",
                ProviderUserId = string.Empty,
                IsActive = true,
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
                LastLoginAt = staticDate,
            },
            new UserAccount
            {
                Id = hrUserId,
                EmployeeId = hrEmployeeId,
                RoleId = hrRoleId,
                Username = "hr",
                Email = "hr@system.local",
                PasswordHash = "$2a$11$.4tMKGhPjw/nquX8naqfeuIdf7YSElDmlBqA5Quwouf9GhuIw2pei", // "admin"
                AuthProvider = "Local",
                ProviderUserId = string.Empty,
                IsActive = true,
                CreatedAt = staticDate,
                UpdatedAt = staticDate,
                LastLoginAt = staticDate,
            });
    }
}

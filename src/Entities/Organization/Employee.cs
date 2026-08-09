using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Employee
{
    [Key]
    public Guid Id { get; set; }

    public Guid DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public Guid PositionId { get; set; }

    public Position Position { get; set; } = null!;

    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string WorkEmail { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateTime HireDate { get; set; }

    public string EmploymentType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

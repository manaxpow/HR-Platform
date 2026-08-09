using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Position
{
    [Key]
    public Guid Id { get; set; }

    public Guid DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public string Title { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

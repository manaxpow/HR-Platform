using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Job
{
    [Key]
    public Guid Id { get; set; }

    public Guid RequirementId { get; set; }

    public Guid DepartmentId { get; set; }

    public Guid PositionId { get; set; }

    public Guid HiringManagerId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string EmploymentType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime PublishedAt { get; set; }

    public DateTime ClosedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

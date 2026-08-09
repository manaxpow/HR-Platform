using System;
using System.ComponentModel.DataAnnotations;

public class UpdateJobRequest
{
    [Required]
    public Guid RequirementId { get; set; }

    [Required]
    public Guid DepartmentId { get; set; }

    [Required]
    public Guid PositionId { get; set; }

    [Required]
    public Guid HiringManagerId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string EmploymentType { get; set; } = string.Empty;
}

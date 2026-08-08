using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class RecruitmentRequirement
{
    [Key]
    public Guid Id { get; set; }

    public Guid DepartmentId { get; set; }

    public Guid PositionId { get; set; }

    public Guid HiringManagerId { get; set; }

    public string Title { get; set; } = string.Empty;

    public int HiringQuantity { get; set; }

    public string Priority { get; set; } = string.Empty;

    public string EmploymentType { get; set; } = string.Empty;

    public string WorkLocation { get; set; } = string.Empty;

    public DateTime ExpectedStartDate { get; set; }

    public DateTime TargetCloseDate { get; set; }

    public string ReasonForHiring { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

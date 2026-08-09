using System;

public class RequirementResponse
{
    public Guid Id { get; set; }

    public Guid DepartmentId { get; set; }

    public string DepartmentName { get; set; } = string.Empty;

    public Guid PositionId { get; set; }

    public string PositionName { get; set; } = string.Empty;

    public Guid HiringManagerId { get; set; }

    public string HiringManagerName { get; set; } = string.Empty;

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

    public string? ApprovalNotes { get; set; }

    public string? RejectionReason { get; set; }

    public string? ClosureNotes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

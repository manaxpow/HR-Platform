using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class RecruitmentRequirement
{
    [Key]
    public Guid Id { get; set; }

    public Guid DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public Guid PositionId { get; set; }

    public Position Position { get; set; } = null!;

    public Guid HiringManagerId { get; set; }

    public Employee HiringManager { get; set; } = null!;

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

    public string? ApprovalNotes { get; private set; }

    public string? RejectionReason { get; private set; }

    public string? ClosureNotes { get; private set; }

    public void Approve(string? notes)
    {
        if (Status != "Pending")
        {
            throw new InvalidOperationException("Only pending requirements can be approved.");
        }

        Status = "Approved";
        ApprovalNotes = notes;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        if (Status != "Pending")
        {
            throw new InvalidOperationException("Only pending requirements can be rejected.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Rejection reason is required.");
        }

        Status = "Rejected";
        RejectionReason = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Close(string? notes)
    {
        if (Status == "Closed")
        {
            throw new InvalidOperationException("Requirement is already closed.");
        }

        Status = "Closed";
        ClosureNotes = notes;
        UpdatedAt = DateTime.UtcNow;
    }
}

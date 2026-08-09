using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Job
{
    [Key]
    public Guid Id { get; set; }

    public Guid RequirementId { get; set; }

    public RecruitmentRequirement Requirement { get; set; } = null!;

    public Guid DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public Guid PositionId { get; set; }

    public Position Position { get; set; } = null!;

    public Guid HiringManagerId { get; set; }

    public Employee HiringManager { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string EmploymentType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime? PublishedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? PublishNotes { get; private set; }
    
    public string? ClosureNotes { get; private set; }

    public void Publish(string? notes)
    {
        if (Status != "Draft" && Status != "Closed")
        {
            throw new InvalidOperationException("Only draft or closed jobs can be published.");
        }

        Status = "Published";
        PublishNotes = notes;
        PublishedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Close(string? notes)
    {
        if (Status != "Published")
        {
            throw new InvalidOperationException("Only published jobs can be closed.");
        }

        Status = "Closed";
        ClosureNotes = notes;
        ClosedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        if (Status != "Closed")
        {
            throw new InvalidOperationException("Only closed jobs can be archived.");
        }

        Status = "Archived";
        UpdatedAt = DateTime.UtcNow;
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Offer
{
    [Key]
    public Guid Id { get; set; }

    public Guid ApplicationId { get; set; }

    public Application Application { get; set; } = null!;

    public Guid TemplateId { get; set; }

    public Template Template { get; set; } = null!;

    public Guid RecruiterId { get; set; }

    public Employee Recruiter { get; set; } = null!;

    public Guid IntegrationId { get; set; }

    public Integration Integration { get; set; } = null!;

    public decimal Salary { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string EmploymentType { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime ExpiryDate { get; set; }

    public string BenefitsNotes { get; set; } = string.Empty;

    public string EmailSubject { get; set; } = string.Empty;

    public string RenderedContent { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }

    public DateTime RespondedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class OnboardingTask
{
    [Key]
    public Guid Id { get; set; }

    public Guid OnboardingId { get; set; }

    public Guid TemplateTaskId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsRequired { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

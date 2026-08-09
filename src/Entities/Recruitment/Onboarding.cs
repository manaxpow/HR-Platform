using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Onboarding
{
    [Key]
    public Guid Id { get; set; }

    public Guid OfferId { get; set; }

    public Offer Offer { get; set; } = null!;

    public Guid TemplateId { get; set; }

    public Template Template { get; set; } = null!;

    public Guid IntegrationId { get; set; }

    public Integration Integration { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public string EmailSubject { get; set; } = string.Empty;

    public string RenderedContent { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }

    public DateTime CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

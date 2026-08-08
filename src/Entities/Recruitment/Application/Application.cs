using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Application
{
    [Key]
    public Guid Id { get; set; }

    public Guid CandidateId { get; set; }

    public Guid JobId { get; set; }

    public Guid SourceId { get; set; }

    public Guid OwnerId { get; set; }

    public string Stage { get; set; } = string.Empty;

    public decimal AiScore { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime AppliedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class JobPublication
{
    [Key]
    public Guid Id { get; set; }

    public Guid JobId { get; set; }

    public Job Job { get; set; } = null!;

    public Guid IntegrationId { get; set; }

    public Integration Integration { get; set; } = null!;

    public string ExternalJobId { get; set; } = string.Empty;

    public string ExternalUrl { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime PublishedAt { get; set; }

    public DateTime ClosedAt { get; set; }
}

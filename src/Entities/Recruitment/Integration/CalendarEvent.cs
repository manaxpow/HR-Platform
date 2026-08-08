using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class CalendarEvent
{
    [Key]
    public Guid Id { get; set; }

    public Guid InterviewId { get; set; }

    public Guid IntegrationId { get; set; }

    public string ExternalEventId { get; set; } = string.Empty;

    public string MeetingUrl { get; set; } = string.Empty;

    public string SyncStatus { get; set; } = string.Empty;

    public DateTime SyncedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

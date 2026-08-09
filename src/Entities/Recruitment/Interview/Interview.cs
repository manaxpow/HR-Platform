using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Interview
{
    [Key]
    public Guid Id { get; set; }

    public Guid ApplicationId { get; set; }

    public Application Application { get; set; } = null!;

    public ICollection<InterviewParticipant> Participants { get; set; } = new List<InterviewParticipant>();

    public ICollection<InterviewEvaluation> Evaluations { get; set; } = new List<InterviewEvaluation>();

    public string Round { get; set; } = string.Empty;

    public DateTime InterviewDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public int DurationMinutes { get; set; }

    public string Room { get; set; } = string.Empty;

    public string MeetingType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

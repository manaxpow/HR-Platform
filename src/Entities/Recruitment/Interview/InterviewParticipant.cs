using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class InterviewParticipant
{
    [Key]
    public Guid Id { get; set; }

    public Guid InterviewId { get; set; }

    public Guid EmployeeId { get; set; }

    public string ParticipantRole { get; set; } = string.Empty;

    public string ResponseStatus { get; set; } = string.Empty;
}

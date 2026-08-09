using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Candidate
{
    [Key]
    public Guid Id { get; set; }

    public ICollection<Application> Applications { get; set; } = new List<Application>();

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string CurrentPosition { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class ApplicationSource
{
    [Key]
    public Guid Id { get; set; }

    public ICollection<Application> Applications { get; set; } = new List<Application>();

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string ExternalSource { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Template
{
    [Key]
    public Guid Id { get; set; }

    public ICollection<TemplateTask> Tasks { get; set; } = new List<TemplateTask>();

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string EmailSubject { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

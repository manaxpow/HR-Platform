using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class TemplateTask
{
    [Key]
    public Guid Id { get; set; }

    public Guid TemplateId { get; set; }

    public Template Template { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsRequired { get; set; }

    public bool IsActive { get; set; }
}

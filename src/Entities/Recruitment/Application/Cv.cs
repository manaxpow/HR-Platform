using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Cv
{
    [Key]
    public Guid Id { get; set; }

    public Guid ApplicationId { get; set; }

    public Application Application { get; set; } = null!;

    public string FileName { get; set; } = string.Empty;

    public string FileUrl { get; set; } = string.Empty;

    public string ParsedContent { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; }
}

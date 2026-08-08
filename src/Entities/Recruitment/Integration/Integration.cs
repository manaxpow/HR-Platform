using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Integration
{
    [Key]
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Provider { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string AccountWorkspace { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ClientId { get; set; } = string.Empty;

    public string EncryptedClientSecret { get; set; } = string.Empty;

    public string CallbackUrl { get; set; } = string.Empty;

    public string SyncMode { get; set; } = string.Empty;

    public int SyncFrequencyMinutes { get; set; }

    public string DataAccess { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime ConnectedAt { get; set; }

    public DateTime LastSyncAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

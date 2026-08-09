using System;

public class CreateDepartmentRequest
{
    public Guid? ManagerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}

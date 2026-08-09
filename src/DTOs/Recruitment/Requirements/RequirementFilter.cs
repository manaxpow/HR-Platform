using System;

public class RequirementFilter
{
    public string? Search { get; set; }

    public Guid? DepartmentId { get; set; }

    public string? Status { get; set; }

    public string? Priority { get; set; }

    public Guid? HiringManagerId { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}

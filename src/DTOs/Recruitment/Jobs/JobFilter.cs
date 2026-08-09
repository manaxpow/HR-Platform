using System;

public class JobFilter
{
    public string? Search { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? Status { get; set; }
    public string? Location { get; set; }
    public string? EmploymentType { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

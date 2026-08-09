using System;

public class UpdateEmployeeRequest
{
    public Guid DepartmentId { get; set; }

    public Guid PositionId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string WorkEmail { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateTime HireDate { get; set; }

    public string EmploymentType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}

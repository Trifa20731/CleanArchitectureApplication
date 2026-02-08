namespace CleanArchitectureApplication.Application.Features.LeaveType.Queries.GetAllLeaveTypes;

public class LeaveTypeDto
{
    public string Name { get; set; } = string.Empty;
    public double DefaultDays { get; set; } = 0;
}
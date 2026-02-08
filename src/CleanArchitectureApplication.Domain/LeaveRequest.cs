using CleanArchitectureApplication.Domain.Common;

namespace CleanArchitectureApplication.Domain;

public class LeaveRequest: BaseEntity
{
    public string RequestingEmployeeId { get; set; } = string.Empty;
    
    public DateTime StartDate { get; set; }
    
    public DateTime EndDate { get; set; }
    
    public LeaveType? LeaveType { get; set; }
    
    public int? LeaveTypeId { get; set; }
    
    public string? RequestComments { get; set; } = string.Empty;

    public DateTime DateRequested { get; set; }

    public bool? Approved { get; set; }

    public bool Cancelled { get; set; }
}
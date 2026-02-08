using MediatR;

namespace CleanArchitectureApplication.Application.Features.LeaveType.Queries.GetAllLeaveTypes;

public class GetLeaveTypeQuery : IRequest<List<LeaveTypeDto>>
{

}
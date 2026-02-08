using AutoMapper;
using CleanArchitectureApplication.Domain;
using CleanArchitectureApplication.Application.Features.LeaveType.Queries.GetAllLeaveTypes;

namespace CleanArchitectureApplication.Application.MappingProfile;

public class LeaveTypeProfile : Profile
{
    public LeaveTypeProfile()
    {
        CreateMap<LeaveTypeDto, LeaveType>().ReverseMap();
    }
}
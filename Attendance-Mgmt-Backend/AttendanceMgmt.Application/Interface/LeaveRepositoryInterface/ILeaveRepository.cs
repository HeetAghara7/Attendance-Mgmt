using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.Interface.LeaveRepositoryInterface;

public interface ILeaveRepository
{
    Task<(List<Leave> items , int totalRecords)> GetLeaveAsync(
        int? month,
        int? year,
        LeaveStatus? status,
        int skip,
        int take,
        int currentUserId
    );

    Task<(List<Leave> leave , int tptalRecoreds)> GetLeaveRequest(
        int? month,
        int? year,
        int skip,
        int take,
        string? search,
        LeaveStatus? status
    );
    
}

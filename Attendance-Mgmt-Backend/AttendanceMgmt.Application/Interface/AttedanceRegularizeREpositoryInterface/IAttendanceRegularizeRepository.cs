using AttendanceMgmt.Domain.Entities;
using AttendanceMgmt.Domain.Enums;

namespace AttendanceMgmt.Application.Interface.AttedanceRegularizeREpositoryInterface;

public interface IAttendanceRegularizeRepository
{
    Task <(List<AttendanceRegularize>, int totalCount)> GetEmployeeAttendanceRegularizeRequest(
        int currentUserId,
        int take,
        int skip,
        RegularizationStatus? status

    );
    Task<(List<AttendanceRegularize> , int totalCount)> GetAllRegularizedRequest(
        int take,
        int skip,
        RegularizationStatus? status,
        string search
    );
}

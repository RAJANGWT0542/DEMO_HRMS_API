
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;

namespace HRManagement.API.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<ApiResponse<dynamic>> GetTodayAttendance(GetTodayAttendanceRequest request);
        Task<ApiResponse> CheckInAttendance(CheckInAttendanceRequest request);

        Task<ApiResponse> CheckOutAttendance(CheckOutAttendanceRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeAttendance(GetEmployeeAttendanceRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeMonthlyAttendance(GetEmployeeMonthlyAttendanceRequest request);
        Task<ApiResponse<dynamic>> GetAllEmployeeMonthlyAttendanceAsync(
            int companyId,
            int branchId,
            int? month,
            int? year,
            int? departmentId = null
        );


        Task<ApiResponse<dynamic>> GetEmployeeAttendanceVideos(
            GetEmployeeAttendanceVideosRequest request);

        Task<ApiResponse<dynamic>> DeleteAttendanceVideoByPublicIdAsync(string publicIds);
    }
}


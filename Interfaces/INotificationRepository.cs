using HRManagement.API.Models.Common;
using HRManagement.API.Models.Notification;

namespace HRManagement.API.Interfaces
{
    public interface INotificationRepository
    {
        Task<ApiResponse<dynamic>> SaveFCMToken(
            SaveFCMTokenRequest request);

        Task<int> GetEmployeeIdByLeaveApplication(int leaveApplicationId);
        Task<string?> GetEmployeeFCMToken(int employeeId);

    }
}
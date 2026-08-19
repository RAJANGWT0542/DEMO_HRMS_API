using HRManagement.API.Models.Common;
using HRManagement.API.Models.Holiday;

namespace HRManagement.API.Interfaces
{
    public interface IHolidayRepository
    {
        Task<ApiResponse<dynamic>> GetHolidays(GetHolidayRequest request);
        Task<ApiResponse<dynamic>> GetUpcomingHolidays(GetUpcomingHolidayRequest request);
    }
}
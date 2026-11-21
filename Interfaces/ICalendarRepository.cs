using System.Collections.Generic;
using System.Threading.Tasks;
using HRManagement.API.Models.Calendar;
using HRManagement.API.Models.Common;

namespace HRManagement.API.Interfaces
{
    public interface ICalendarRepository
    {
        Task<ApiResponse<List<CalendarEventItem>>> GetCalendarEventsAsync(GetCalendarEventsRequest request);
        Task<ApiResponse<CalendarEventItem>> CreateCalendarEventAsync(CreateCalendarEventRequest request);
        Task<ApiResponse<CalendarEventItem>> UpdateCalendarEventAsync(int eventId, CreateCalendarEventRequest request);
        Task<ApiResponse<bool>> DeleteCalendarEventAsync(int eventId, int? employeeId);
        Task<ApiResponse<List<CalendarAlertItem>>> GetUpcomingAlertsAsync(int? employeeId, int? companyId, int? branchId);
        Task<string> ExportIcsCalendarAsync(int eventId);
    }
}

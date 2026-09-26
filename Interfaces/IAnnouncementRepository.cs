
using HRManagement.API.Models;
using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Leave;
using HRManagement.API.Models.OTP;

namespace HRManagement.API.Interfaces
{
    public interface IAnnouncementRepository
    {
        Task<dynamic> SaveAnnouncementAsync(AnnouncementRequest request);
        Task<dynamic> GetAnnouncementAsync(GetAnnouncementRequest request);
        Task<dynamic> DeleteAnnouncementAsync(int announcementId, int? modifiedBy);
    }
}
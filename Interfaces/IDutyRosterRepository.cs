using HRManagement.API.Models;

namespace HRManagement.API.Interfaces
{
    public interface IDutyRosterRepository
    {
        Task<IEnumerable<dynamic>> GetDutyRosterAsync(
            DutyRosterRequest request
        );
        Task<IEnumerable<dynamic>> GetDepartmentEmployeeCountAsync(
           int companyId,
           int branchId
       );
    }
}
using HRManagement.API.Models.Employee;
using HRManagement.Models;

namespace HRManagement.Interfaces
{
    public interface IEmployeeSalarySlipPasswordRepository
    {
        Task<dynamic?> SaveUpdateEmployeeSalarySlipPasswordAsync(
            SaveEmployeeSalarySlipPasswordRequest request);

        Task<dynamic?> SaveUpdateSalarySlipMasterPasswordAsync(
        SaveSalarySlipMasterPasswordRequest request);


        Task<object> ValidateSalarySlipPasswordAsync(
        int employeeId,
        string password);


    }
}
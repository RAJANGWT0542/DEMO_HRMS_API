using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Employee
{
    public class SaveEmployeeSalarySlipPasswordRequest
    {
        [Required]
        public string EmployeeIds { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public int? CreatedBy { get; set; }
    }
}
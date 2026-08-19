namespace HRManagement.API.Models
{
    public class SalarySlipRequest
    {
        public int EmployeeId { get; set; }

        public int SalaryMonth { get; set; }

        public int SalaryYear { get; set; }
    }
}
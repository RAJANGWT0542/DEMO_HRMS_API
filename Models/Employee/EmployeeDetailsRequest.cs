namespace HRManagement.API.Models.Employee
{
    public class EmployeeDetailsRequest
    {
        public int? EmployeeId { get; set; }

        public string? EmployeeCode { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
    }
}
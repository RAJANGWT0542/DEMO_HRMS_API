namespace HRManagement.API.Models.Leave
{
    public class GetEmployeeLeaveDashboardRequest
    {
        public int EmployeeId { get; set; }

        public int? Year { get; set; }
    }
}
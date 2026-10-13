namespace HRManagement.API.Models.Employee
{
    public class EmployeeAdvanceEligibilityModel
    {
        public int EmployeeId { get; set; }

        public decimal MonthlyBasicSalary { get; set; }

        public decimal EligibleAdvance { get; set; }

        public decimal TotalTakenTillDate { get; set; }

        public decimal CurrentOutstanding { get; set; }

        public decimal AvailableLimit { get; set; }
    }
}
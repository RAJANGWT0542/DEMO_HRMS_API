namespace HRManagement.API.Models.Request
{
    public class EmployeeExpenseSummaryRequest
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
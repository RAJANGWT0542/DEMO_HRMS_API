namespace HRManagement.API.Models.Requests
{
    public class GenerateMonthlySalaryRequest
    {
        public int? SalaryMonth { get; set; }

        public int? SalaryYear { get; set; }

        public int? CreatedBy { get; set; }
    }
}
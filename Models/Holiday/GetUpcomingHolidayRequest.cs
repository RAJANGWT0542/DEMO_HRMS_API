namespace HRManagement.API.Models.Holiday
{
    public class GetUpcomingHolidayRequest
    {
        public int CompanyId { get; set; }

        public int BranchId { get; set; }
        public int? Year { get; set; }
    }
}
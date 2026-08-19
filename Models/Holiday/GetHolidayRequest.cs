namespace HRManagement.API.Models.Holiday
{
    public class GetHolidayRequest
    {
        public int CompanyId { get; set; }

        public int? BranchId { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}
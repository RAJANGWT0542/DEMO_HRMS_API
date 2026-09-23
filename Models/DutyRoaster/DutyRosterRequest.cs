namespace HRManagement.API.Models
{
    public class DutyRosterRequest
    {
        public int CompanyId { get; set; }

        public int BranchId { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }
        public int? DepartmentId { get; set; }

    }
}
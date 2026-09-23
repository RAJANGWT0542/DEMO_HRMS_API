namespace HRManagement.API.Models.Employee
{
    public class ApproveEmployeeResignationRequest
    {
        public int ResignationId { get; set; }

        public DateTime ApprovedLastWorkingDate { get; set; }

        public bool IsNoticePeriod { get; set; }

        public int? NoticePeriodDays { get; set; }

        public int ApprovedBy { get; set; }

        public string? ApprovalRemarks { get; set; }
    }
}
namespace HRManagement.API.Models.Employee
{
    public class InsertEmployeeResignationRequest
    {
        public int EmployeeId { get; set; }

        public DateTime ResignationDate { get; set; }

        public DateTime RequestedLastWorkingDate { get; set; }

        public string? Reason { get; set; }

        public string? EmployeeRemarks { get; set; }

        public int? CreatedBy { get; set; }
    }
}
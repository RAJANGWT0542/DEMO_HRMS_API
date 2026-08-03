namespace HRManagement.API.Models.Leave
{
    public class AllocateEmployeeLeaveRequest
    {
        public int EmployeeId { get; set; }

        public int LeaveTypeId { get; set; }

        public int Year { get; set; }

        public decimal AllocatedLeaves { get; set; }

        public int UpdatedBy { get; set; }
    }
}
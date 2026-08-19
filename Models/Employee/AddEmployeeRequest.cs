namespace HRManagement.API.Models.Employee
{
    public class AddEmployeeRequest
    {
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }

        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public int? ShiftId { get; set; }
        public int? ReportingManagerId { get; set; }

        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }

        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public string? MaritalStatus { get; set; }
        public string? BloodGroup { get; set; }

        public string Email { get; set; }
        public string? PersonalEmail { get; set; }

        public string MobileNo { get; set; }
        public string? AlternateMobileNo { get; set; }

        public DateTime? JoiningDate { get; set; }
        public DateTime? ConfirmationDate { get; set; }

        public string EmployeeType { get; set; }
        public string EmploymentStatus { get; set; }

        public string? ProfilePhoto { get; set; }
        public string? Signature { get; set; }

        public string? AadhaarNo { get; set; }
        public string? PANNo { get; set; }
        public string? UANNo { get; set; }
        public string? PFNo { get; set; }
        public string? ESICNo { get; set; }

        public int CreatedBy { get; set; }
    }
}
namespace HRManagement.API.Models.Employee
{
    public class UpdateEmployeeBankDetailsRequest
    {
        public int EmployeeId { get; set; }

        public string BankName { get; set; } = string.Empty;

        public string BranchName { get; set; } = string.Empty;

        public string AccountHolderName { get; set; } = string.Empty;

        public string AccountNumber { get; set; } = string.Empty;

        public string IFSCCode { get; set; } = string.Empty;

        public string AccountType { get; set; } = string.Empty;

        public string? UPIId { get; set; }

        public bool IsSalaryAccount { get; set; }

        public int ModifiedBy { get; set; }
    }
}
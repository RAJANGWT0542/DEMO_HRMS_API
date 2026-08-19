namespace HRManagement.API.Models.Employee
{
    public class InsertEmployeeEducationRequest
    {
        public int EmployeeId { get; set; }

        public string Qualification { get; set; } = string.Empty;

        public string InstituteName { get; set; } = string.Empty;

        public string? University { get; set; }

        public int PassingYear { get; set; }

        public decimal? Percentage { get; set; }

        public string? Grade { get; set; }

        public string? CertificatePath { get; set; }

        public bool IsActive { get; set; } = true;

        public int? CreatedBy { get; set; }
    }
}
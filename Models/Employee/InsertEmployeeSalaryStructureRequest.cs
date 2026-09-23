namespace HRManagement.API.Models
{
    public class InsertEmployeeSalaryStructureRequest
    {
        public int EmployeeId { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal HRA { get; set; } = 0;
        public decimal TA { get; set; } = 0;
        public decimal DA { get; set; } = 0;

        public decimal ConveyanceAllowance { get; set; } = 0;
        public decimal MedicalAllowance { get; set; } = 0;
        public decimal SpecialAllowance { get; set; } = 0;
        public decimal OtherAllowance { get; set; } = 0;

        public decimal PFEmployee { get; set; } = 0;
        public decimal ESICEmployee { get; set; } = 0;
        public decimal ProfessionalTax { get; set; } = 0;
        public decimal TDS { get; set; } = 0;
        public decimal OtherDeduction { get; set; } = 0;

        public DateTime EffectiveFrom { get; set; }
        public decimal AnnualCTC { get; set; } = 0;
        public int? CreatedBy { get; set; }
    }
}
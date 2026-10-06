public class EmployeeAdvanceRequestModel
{
    public int AdvanceRequestId { get; set; }

    public int EmployeeId { get; set; }

    public string AdvanceType { get; set; } = string.Empty;

    public DateTime RequestDate { get; set; }

    public DateTime RequiredByDate { get; set; }

    public decimal RequestedAmount { get; set; }

    public decimal MaximumEligibleAmount { get; set; }

    public int NumberOfInstallments { get; set; }

    public string RepaymentMethod { get; set; } = string.Empty;

    public DateTime? DeductionStartMonth { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string? PurposeCategory { get; set; }

    public string? Remarks { get; set; }

    public int? CreatedBy { get; set; }
}
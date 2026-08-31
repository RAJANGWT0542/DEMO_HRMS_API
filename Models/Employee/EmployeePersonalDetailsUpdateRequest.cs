public class EmployeePersonalDetailsUpdateRequest
{
    public int EmployeeId { get; set; }

    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }

    public string? Gender { get; set; }
    public DateTime? DOB { get; set; }
    public string? MaritalStatus { get; set; }
    public string? BloodGroup { get; set; }

    public string? Email { get; set; }
    public string? PersonalEmail { get; set; }

    public string? MobileNo { get; set; }
    public string? AlternateMobileNo { get; set; }

    public DateTime? JoiningDate { get; set; }
    public DateTime? ConfirmationDate { get; set; }

    public string? AadhaarNo { get; set; }
    public string? PANNo { get; set; }
    public string? UANNo { get; set; }
    public string? ESICNo { get; set; }

    public int? ModifiedBy { get; set; }
}
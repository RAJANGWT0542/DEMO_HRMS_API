public class AddBranchRequest
{
    public int CompanyId { get; set; }


    public string BranchName { get; set; }
    public string BranchShortName { get; set; }

    public string? BranchType { get; set; }

    public string Email { get; set; }
    public string PhoneNo { get; set; }
    public string? AlternatePhoneNo { get; set; }

    public string? GSTNo { get; set; }

    public string AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }

    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public string PinCode { get; set; }

    public string? ManagerName { get; set; }

    public bool IsHeadOffice { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public int? CreatedBy { get; set; }

    // Location
    public decimal? BranchLatitude { get; set; }
    public decimal? BranchLongitude { get; set; }

    public string? BranchAddress { get; set; }

    // Attendance
    public decimal? AttendanceRadiusMeters { get; set; }
}

namespace HRManagement.API.Models.Company
{
    public class AddCompanyRequest
    {
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
        public string CompanyShortName { get; set; }
        public string RegistrationNo { get; set; }
        public string GSTNo { get; set; }
        public string PANNo { get; set; }
        public string CINNo { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string? AlternatePhoneNo { get; set; }
        public string? Website { get; set; }
        public string? Logo { get; set; }
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string PinCode { get; set; }
        public string TimeZone { get; set; }
        public string Currency { get; set; }
        public DateTime FinancialYearStart { get; set; }
        public DateTime FinancialYearEnd { get; set; }
        public decimal? CompanyLatitude { get; set; }

        public decimal? CompanyLongitude { get; set; }

        public decimal? AttendanceRadiusMeters { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
    }
}
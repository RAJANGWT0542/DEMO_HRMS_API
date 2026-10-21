namespace HRManagement.API.Models
{
    public class GetSignaturesMasterRequest
    {
        public List<string>? SignatureTypes { get; set; }

        public int? CompanyId { get; set; }

        public int? BranchId { get; set; }

        public bool? IsActive { get; set; } = true;
    }
}
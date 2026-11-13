public class UpdateEmployeeDocumentVerificationRequest
{
    public int DocumentId { get; set; }
    public bool IsVerified { get; set; }
    public int ModifiedBy { get; set; }
}
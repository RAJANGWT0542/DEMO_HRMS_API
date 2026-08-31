public class EmployeeDocumentInsertUpdateRequest
{
    public int? DocumentId { get; set; }

    public int? EmployeeId { get; set; }

    public string? DocumentType { get; set; }

    public string? DocumentNumber { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public string? Remarks { get; set; }

    public bool? IsVerified { get; set; }

    public bool? IsActive { get; set; }

    public int? UserId { get; set; }

    public bool? IsEmployeeUpdateAllowed { get; set; }
}
public class UpdateClientSideEmployeeAllowedToDateRequest
{
    public int PermissionId { get; set; }

    public DateTime ToDate { get; set; }

    public int? ModifiedBy { get; set; }
}
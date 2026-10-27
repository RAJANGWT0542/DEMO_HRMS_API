namespace HRManagement.API.Models
{
    public class MenuMasterRequest
    {
        public int? MenuId { get; set; }

        public string MenuKey { get; set; } = string.Empty;

        public string MenuName { get; set; } = string.Empty;

        public string MenuPath { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
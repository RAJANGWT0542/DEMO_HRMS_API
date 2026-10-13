using System.ComponentModel.DataAnnotations;

namespace HRManagement.Models
{
    public class SaveSalarySlipMasterPasswordRequest
    {
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public int? CreatedBy { get; set; }
    }
}
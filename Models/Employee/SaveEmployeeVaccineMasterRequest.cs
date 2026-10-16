
using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Employee
{
    public class SaveEmployeeVaccineMasterRequest
    {
        public int? VaccineId { get; set; }

        [Required]
        [StringLength(100)]
        public string VaccineName { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public int? CreatedBy { get; set; }
    }
}

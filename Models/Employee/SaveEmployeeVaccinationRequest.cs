
using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Employee
{
    public class SaveEmployeeVaccinationRequest
    {
        [Range(1, int.MaxValue)]
        public int EmployeeId { get; set; }

        [Range(1, int.MaxValue)]
        public int VaccineId { get; set; }

        public bool IsVaccinated { get; set; }

        public DateTime? VaccinatedDateTime { get; set; }

        public int? CreatedBy { get; set; }

        public int? ModifiedBy { get; set; }
    }
}

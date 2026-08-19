using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Employee
{
    public class UpdateEmployeeUpdatePermissionRequest
    {
        public int EmployeeId { get; set; }

        /// <summary>
        /// 0 = Address, 1 = Bank, 2 = Document
        /// </summary>
        public EmployeeUpdatePermissionType Type { get; set; }

        /// <summary>
        /// true = Employee can update
        /// false = Employee cannot update
        /// </summary>
        public bool IsEmployeeUpdateAllowed { get; set; }
    }

    public enum EmployeeUpdatePermissionType
    {
        /// <summary>
        /// Address details
        /// </summary>
        Address = 0,

        /// <summary>
        /// Bank details
        /// </summary>
        Bank = 1,

        /// <summary>
        /// Document details
        /// </summary>
        Document = 2
    }
}
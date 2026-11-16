using HRManagement.API.Models;
using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Attendance;
using HRManagement.API.Models.Branch;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Department;
using HRManagement.API.Models.Designation;
using HRManagement.API.Models.Employee;
using HRManagement.API.Models.Leave;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Requests;

namespace HRManagement.API.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<ApiResponse> GetEmployees(EmployeeFilterRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeDetails(EmployeeDetailsRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeAttendanceDetails(EmployeeDetailsRequest request);
        Task<ApiResponse<dynamic>> GetAppliedLeaves(GetAppliedLeaveRequest request);
        Task<ApiResponse<dynamic>> ApplyEmployeeLeave(ApplyLeaveRequest request);
        Task<ApiResponse<dynamic>> AllocateEmployeeLeave(AllocateEmployeeLeaveRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeLeaveDashboard(GetEmployeeLeaveDashboardRequest request);
        Task<ApiResponse<dynamic>> ApproveRejectLeave(ApproveRejectLeaveRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeLeaveStatus(GetEmployeeLeaveStatusRequest request);
        Task<ApiResponse<dynamic>> GetEmployeesBranchWise(GetEmployeesBranchWiseRequest request);
        Task<ApiResponse<dynamic>> GetBranchesByCompany(GetBranchesByCompanyRequest request);
        Task<ApiResponse<dynamic>> GetAttendanceDashboard(GetAttendanceDashboardRequest request);
        Task<ApiResponse<dynamic>> AddEmployee(AddEmployeeRequest request);
        Task<ApiResponse<dynamic>> GetAdminHRDetails(GetAdminHRDetailsRequest request);
        Task<ApiResponse<dynamic>> GetDepartments(GetDepartmentsRequest request);
        Task<ApiResponse<dynamic>> GetDesignations(GetDesignationsRequest request);
        Task<ApiResponse<dynamic>> UpdateEmployeeAddress(UpdateEmployeeAddressRequest request);
        Task<ApiResponse<dynamic>> UpdateEmployeeBankDetails(UpdateEmployeeBankDetailsRequest request);
        Task<ApiResponse> InsertEmployeeEducation(InsertEmployeeEducationRequest request);
        Task<ApiResponse> GetEmployeeEducation(GetEmployeeEducationRequest request);
        Task<ApiResponse> AddEmployeeDocument(AddEmployeeDocumentRequest request);
        Task<ApiResponse> GetEmployeeDocuments(GetEmployeeDocumentsRequest request);
        Task<ApiResponse> SaveEmployeeBankDetails(SaveEmployeeBankDetailsRequest request);
        Task<ApiResponse> GetEmployeeBankDetails(int employeeId);
        Task<ApiResponse<dynamic>> GetEmployeesByBranchIds(GetEmployeesByBranchIdsRequest request);
        Task<object> GetEmployeeUpdatePermissions(GetEmployeeUpdatePermissionsRequest request);
        Task<object> UpdateEmployeeUpdatePermission(UpdateEmployeeUpdatePermissionRequest request);
        Task<object> InsertEmployeeSalaryStructure(InsertEmployeeSalaryStructureRequest request);
        Task<object> GetEmployeeSalaryStructure(int employeeId);
        Task<object> GenerateMonthlySalary(GenerateMonthlySalaryRequest request);

        Task<object> GetEmployeeSalaryMonthWise(GetEmployeeSalaryMonthWiseRequest request);
        Task<string?> GenerateSalarySlip(SalarySlipRequest request);
        Task<string?> GenerateEmployeeSalaryMonthWiseSlip(GetEmployeeSalaryMonthWiseRequest request);
        Task<object> GetAttendanceLogs(GetAttendanceLogsRequest request);
        Task<ApiResponse<dynamic>> DisableEmployee(int employeeId, int? modifiedBy);
        Task<ApiResponse<dynamic>> EnableEmployee(int employeeId, int? modifiedBy);
        Task<object> ApplyWorkFromHome(ApplyWorkFromHomeRequest request);

        Task<ApiResponse<dynamic>> InsertUpdateEmployeeDocument(EmployeeDocumentInsertUpdateRequest request);
        Task<ApiResponse<dynamic>> UpdateEmployeePersonalDetails(EmployeePersonalDetailsUpdateRequest request);
        Task<ApiResponse<dynamic>> UpdateClientSideEmployeeAllowedToDateAsync(UpdateClientSideEmployeeAllowedToDateRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeAllocatedLeaveTypesAsync(GetEmployeeAllocatedLeaveTypesRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeWorkAnniversariesAsync(GetEmployeeWorkAnniversariesRequest request);
        Task<ApiResponse<dynamic>> UpdateEmployeeAsync(
            UpdateEmployeeRequest request
        );
        Task<ApiResponse<dynamic>> InsertEmployeeResignationAsync(InsertEmployeeResignationRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeResignationsAsync(GetEmployeeResignationsRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeGenderAndTypeSummaryAsync(GetEmployeeGenderAndTypeSummaryRequest request);
        Task<ApiResponse<dynamic>> ApproveEmployeeResignationAsync(ApproveEmployeeResignationRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeStatusSummaryAsync(GetEmployeeStatusSummaryRequest request);
        Task<ApiResponse<dynamic>> GenerateMonthlyPayrollAsync(GenerateMonthlyPayrollRequest request);
        Task<dynamic> CheckClientSideEmployeeAllowedAsync(int employeeId);
        Task<dynamic> AddEmployeeOvertimeAllowedAsync(AddEmployeeOvertimeAllowedRequest request);

        Task<dynamic> CheckEmployeeAttendanceAllowedAsync(
            int? employeeId,
            DateTime? fromDate,
            DateTime? toDate);
        Task<dynamic> AddAppVersionAsync(AppVersionRequest request);

        Task<dynamic> GetLatestAppVersionAsync(string platform);
        Task<ApiResponse<dynamic>> GetEmployee60Async(
            GetEmployee60Request request
        );

        Task<EmployeeAdvanceEligibilityModel?>
            GetEmployeeAdvanceEligibilityAsync(int employeeId);

        Task<object> GetEmployeeLeaveRequestsAsync(EmployeeLeaveRequest request);
        Task<dynamic?> SaveEmployeeVaccineMasterAsync(
           SaveEmployeeVaccineMasterRequest request);

        Task<IEnumerable<dynamic>> GetEmployeeVaccineMasterAsync(
           int? vaccineId,
           bool? isActive);

        Task<dynamic?> SaveEmployeeVaccinationAsync(
           SaveEmployeeVaccinationRequest request);
        Task<dynamic> UpdateEmployeeAllowSelfie(
         UpdateEmployeeAllowSelfieRequest request);

        Task<dynamic?> GetEmployeeAllowSelfie(int employeeId);
        Task<ApiResponse<dynamic>> SaveEmployeeExperienceAsync(
        SaveEmployeeExperienceRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeExperienceAsync(
        GetEmployeeExperienceRequest request);

        Task<ApiResponse<dynamic>> DeleteEmployeeExperienceAsync(
         DeleteEmployeeExperienceRequest request);
        Task<ApiResponse<dynamic>> UpdateEmployeeDocumentVerificationAsync(
   UpdateEmployeeDocumentVerificationRequest request);
        Task<ApiResponse<dynamic>> GetEmployeeAllLeaveTypes(
         GetEmployeeAllLeaveTypesRequest request);



    }
}

using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;

namespace HRManagement.API.Repositories
{
    public class EmployeeAdvanceRepository : IEmployeeAdvanceRepository
    {
        private readonly IConfiguration _configuration;

        public EmployeeAdvanceRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<dynamic?> GetEmployeeAdvanceDashboardAsync(
            EmployeeAdvanceDashboardRequest request)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var parameters = new DynamicParameters();

            parameters.Add("@FinancialYearStart", request.FinancialYearStart);
            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@DepartmentId", request.DepartmentId);

            var result = await connection.QueryFirstOrDefaultAsync(
                "dbo.SP_GetEmployeeAdvanceDashboard",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }


        public async Task<IEnumerable<dynamic>> GetPendingAdvanceRequestsAsync(
            int financialYearStart,
            int? employeeId = null,
            int? departmentId = null)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var fromDate = new DateTime(financialYearStart, 4, 1);
            var toDate = new DateTime(financialYearStart + 1, 3, 31);

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", employeeId);
            parameters.Add("@DepartmentId", departmentId);
            parameters.Add("@Status", "Pending");
            parameters.Add("@FromDate", fromDate);
            parameters.Add("@ToDate", toDate);

            var result = await connection.QueryAsync(
                "dbo.SP_GetEmployeeAdvanceRequests",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<IEnumerable<dynamic>> GetApprovedAdvanceRequestsAsync(
            int financialYearStart,
            int? employeeId = null,
            int? departmentId = null)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var fromDate = new DateTime(financialYearStart, 4, 1);
            var toDate = new DateTime(financialYearStart + 1, 3, 31);

            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", employeeId);
            parameters.Add("@DepartmentId", departmentId);
            parameters.Add("@Status", "Approved");
            parameters.Add("@FromDate", fromDate);
            parameters.Add("@ToDate", toDate);

            var result = await connection.QueryAsync(
                "dbo.SP_GetEmployeeAdvanceRequests",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }


        public async Task<dynamic?> RecordAdvanceRepaymentAsync(
            RecordAdvanceRepaymentRequest request)
        {
            try
            {
                using IDbConnection connection = new SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection"));

                var parameters = new DynamicParameters();
                parameters.Add("@RepaymentId", request.RepaymentId);
                parameters.Add("@PaymentAmount", request.PaymentAmount);
                parameters.Add("@PaidDate", request.PaidDate);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@ModifiedBy", request.ModifiedBy);

                using var multi = await connection.QueryMultipleAsync(
                    "dbo.SP_RecordAdvanceRepayment",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var installment = await multi.ReadFirstOrDefaultAsync<dynamic>();

                if (installment == null)
                    throw new Exception("No repayment record returned.");

                var advance = await multi.ReadFirstOrDefaultAsync<dynamic>();

                return new
                {
                    Status = 1,
                    Message = "Advance repayment recorded successfully.",
                    Installment = installment,
                    Advance = advance
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Record repayment error: {ex}");
                throw;
            }
        }



        public async Task<dynamic> GetEmployeeAdvanceSalarySummaryAsync(
            int employeeId)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            using var multi = await connection.QueryMultipleAsync(
                "dbo.SP_GetEmployeeAdvanceSalarySummary",
                new { EmployeeId = employeeId },
                commandType: CommandType.StoredProcedure);

            var summaryRecords = (await multi.ReadAsync<dynamic>()).ToList();

            var repaymentHistory = (await multi.ReadAsync<dynamic>()).ToList();

            return new
            {
                EmployeeSummary = summaryRecords.FirstOrDefault(),
                RepaymentHistory = repaymentHistory
            };
        }



        public async Task<dynamic?> GetEmployeeCurrentMonthAdvanceAsync(
            EmployeeCurrentMonthAdvanceRequest request)
        {
            using IDbConnection connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );

            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeId", request.EmployeeId, DbType.Int32);

            var result = await connection.QueryAsync(
                "dbo.SP_GetEmployeeCurrentMonthAdvance",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result.ToList();
        }





    }
}
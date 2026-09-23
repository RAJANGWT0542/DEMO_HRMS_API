using Dapper;
using HRManagement.API.Interfaces;
using HRManagement.API.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HRManagement.API.Repository
{
    public class DutyRosterRepository : IDutyRosterRepository
    {
        private readonly IConfiguration _configuration;

        public DutyRosterRepository(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<IEnumerable<dynamic>> GetDutyRosterAsync(
    DutyRosterRequest request)
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using var connection = new SqlConnection(connectionString);

            var parameters = new DynamicParameters();

            parameters.Add(
                "@CompanyId",
                request.CompanyId,
                DbType.Int32
            );

            parameters.Add(
                "@BranchId",
                request.BranchId,
                DbType.Int32
            );

            parameters.Add(
                "@Year",
                request.Year,
                DbType.Int32
            );

            parameters.Add(
                "@Month",
                request.Month,
                DbType.Int32
            );

            parameters.Add(
                "@DepartmentId",
                request.DepartmentId,
                DbType.Int32
            );

            var result = await connection.QueryAsync(
                "SP_GetEmployeeDutyRoster",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<IEnumerable<dynamic>> GetDepartmentEmployeeCountAsync(
        int companyId,
        int branchId)
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");
            using var connection =
                new SqlConnection(connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId, DbType.Int32);
            parameters.Add("@BranchId", branchId, DbType.Int32);
            var result = await connection.QueryAsync(
                "SP_GetDepartmentEmployeeCount",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }



    }
}
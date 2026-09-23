using Dapper;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.EmployeePermission;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HRManagement.API.Repository
{
    public class EmployeePermissionRepository : IEmployeePermissionRepository
    {
        private readonly IConfiguration _configuration;

        public EmployeePermissionRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<dynamic?> UpdateEmployeePermissionAsync(
            UpdateEmployeePermissionRequest request,
            int modifiedBy)
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception(
                    "Database connection string is not configured."
                );
            }

            using var connection =
                new SqlConnection(connectionString);

            var parameters = new DynamicParameters();

            parameters.Add(
                "@PermissionId",
                request.PermissionId,
                DbType.Int32
            );

            parameters.Add(
                "@FromDate",
                request.FromDate,
                DbType.Date
            );

            parameters.Add(
                "@ToDate",
                request.ToDate,
                DbType.Date
            );

            parameters.Add(
                "@HospitalName",
                request.HospitalName,
                DbType.String
            );

            parameters.Add(
                "@Reason",
                request.Reason,
                DbType.String
            );

            parameters.Add(
                "@ModifiedBy",
                modifiedBy,
                DbType.Int32
            );

            var result =
                await connection.QueryFirstOrDefaultAsync(
                    "SP_UpdateEmployeePermission",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            return result;
        }
    }
}
using BCrypt.Net;
using Dapper;
using HRManagement.API.Models.Employee;
using HRManagement.Interfaces;
using HRManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;


namespace YourProject.Repositories
{
    public class EmployeeSalarySlipPasswordRepository
        : IEmployeeSalarySlipPasswordRepository
    {
        private readonly IConfiguration _configuration;

        public EmployeeSalarySlipPasswordRepository(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<dynamic?> SaveUpdateEmployeeSalarySlipPasswordAsync(
            SaveEmployeeSalarySlipPasswordRequest request)
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Database connection string is not configured.");
            }

            // Hash password before saving
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password,
                workFactor: 12);

            using var connection = new SqlConnection(connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeIds", request.EmployeeIds);
            parameters.Add("@PasswordHash", passwordHash);
            parameters.Add("@CreatedBy", request.CreatedBy);

            // Return the exact result returned by the stored procedure
            var result = await connection.QueryFirstOrDefaultAsync(
                "dbo.SP_SaveUpdateEmployeeSalarySlipPassword",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }


        public async Task<dynamic?> SaveUpdateSalarySlipMasterPasswordAsync(
        SaveSalarySlipMasterPasswordRequest request)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Database connection string is not configured.");
            }

            // Hash master password using BCrypt
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password,
                workFactor: 12);

            using var connection = new SqlConnection(connectionString);

            var parameters = new DynamicParameters();

            parameters.Add("@PasswordHash", passwordHash);
            parameters.Add("@CreatedBy", request.CreatedBy);

            // Execute master password stored procedure
            var result = await connection.QueryFirstOrDefaultAsync(
                "dbo.SP_SaveUpdateEmployeeSalarySlipMasterPassword",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }





        public async Task<object> ValidateSalarySlipPasswordAsync(
        int employeeId,
        string password)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var data = await connection.QueryFirstOrDefaultAsync(
                "dbo.SP_ValidateSalarySlipPassword",
                new
                {
                    EmployeeId = employeeId,
                    Password = password
                },
                commandType: CommandType.StoredProcedure);

            if (data == null)
            {
                return new
                {
                    IsValid = false,
                    Message = "Password configuration not found.",
                    PasswordType = (string?)null
                };
            }

            string? masterHash = data.MasterPasswordHash;
            string? employeeHash = data.EmployeePasswordHash;

            // Check master password first
            if (!string.IsNullOrWhiteSpace(masterHash) &&
                BCrypt.Net.BCrypt.Verify(password, masterHash))
            {
                return new
                {
                    IsValid = true,
                    Message = "Password validated successfully.",
                    PasswordType = "Master"
                };
            }

            // Check employee-specific password
            if (!string.IsNullOrWhiteSpace(employeeHash) &&
                BCrypt.Net.BCrypt.Verify(password, employeeHash))
            {
                return new
                {
                    IsValid = true,
                    Message = "Password validated successfully.",
                    PasswordType = "Employee"
                };
            }

            return new
            {
                IsValid = false,
                Message = "Invalid password.",
                PasswordType = (string?)null
            };
        }
    }
}
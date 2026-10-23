using System.Data;
using System.Text.Json;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Request;
using HRManagement.API.Models.Requests;

namespace HRManagement.API.Repository
{
    public class EmployeeExpenseRepository : IEmployeeExpenseRepository
    {
        private readonly DapperContext _context;

        public EmployeeExpenseRepository(DapperContext context)
        {
            _context = context;
        }



        public async Task<ApiResponse<dynamic>> InsertUpdateEmployeeExpense(
            EmployeeExpenseRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@ClaimId", request.ClaimId);
                parameters.Add("@EmployeeId", request.EmployeeId);
                parameters.Add("@EmployeeName", request.EmployeeName);
                parameters.Add("@Department", request.Department);
                parameters.Add("@ExpenseType", request.ExpenseType);
                parameters.Add("@ExpenseDate", request.ExpenseDate?.Date);
                parameters.Add("@ExpenseCategory", request.ExpenseCategory);
                parameters.Add("@PaymentMode", request.PaymentMode);
                parameters.Add("@Purpose", request.Purpose);
                parameters.Add("@Description", request.Description);
                parameters.Add("@ProjectClient", request.ProjectClient);
                parameters.Add("@Amount", request.Amount);
                parameters.Add("@Status", request.Status);
                parameters.Add("@ApprovedBy", request.ApprovedBy);

                // Serialize all attachments without FileSize.
                string? attachmentJson = request.Attachments == null
                    ? null
                    : System.Text.Json.JsonSerializer.Serialize(
                        request.Attachments.Select(a => new
                        {
                            fileName = a.FileName,
                            contentType = a.ContentType,
                            base64Data = a.Base64Data
                        })
                    );

                parameters.Add(
                    "@Attachments",
                    attachmentJson,
                    DbType.String
                );

                var result = await connection.QueryFirstOrDefaultAsync(
                    "dbo.SP_InsertUpdateEmployeeExpense",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from database.",
                        Data = null,
                        Token = null
                    };
                }

                // Read every column returned by the stored procedure.
                var row = (IDictionary<string, object>)result;

                int success = Convert.ToInt32(row["Success"]);
                string message =
                    Convert.ToString(row["Message"]) ?? string.Empty;

                object? data = success == 1
                    ? row
                        .Where(x =>
                            x.Key != "Success" &&
                            x.Key != "Message")
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value == DBNull.Value ? null : x.Value
                        )
                    : null;

                return new ApiResponse<dynamic>
                {
                    Status = success,
                    Message = message,
                    Data = data,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }




        public async Task<ApiResponse<dynamic>> GetEmployeeExpense(
            GetEmployeeExpenseRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@ClaimId", request.ClaimId);
                parameters.Add("@EmployeeId", request.EmployeeId);
                parameters.Add("@FromDate", request.FromDate);
                parameters.Add("@ToDate", request.ToDate);

                var result = (await connection.QueryAsync(
                    "dbo.SP_GetEmployeeExpense",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                foreach (var item in result)
                {
                    if (item is IDictionary<string, object> row &&
                        row.TryGetValue("Attachments", out var attachments))
                    {
                        if (attachments == null || attachments == DBNull.Value)
                        {
                            row["Attachments"] = new List<object>();
                        }
                        else
                        {
                            var json = attachments.ToString();

                            row["Attachments"] = string.IsNullOrWhiteSpace(json)
                                ? new List<object>()
                                : JsonSerializer.Deserialize<List<JsonElement>>(json)
                                ?? new List<JsonElement>();
                        }
                    }
                }

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = result.Count > 0
                        ? "Expense claims fetched successfully."
                        : "No expense claims found.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }




        public async Task<ApiResponse<dynamic>> GetEmployeeExpenseSummary(
            EmployeeExpenseSummaryRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();

                parameters.Add("@FromDate", request.FromDate?.Date);
                parameters.Add("@ToDate", request.ToDate?.Date);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_GetEmployeeExpenseSummary",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No expense summary returned.",
                        Data = null,
                        Token = null
                    };
                }

                return new ApiResponse<dynamic>
                {
                    Status = 1,
                    Message = "Expense summary fetched successfully.",
                    Data = result,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }


        public async Task<ApiResponse<dynamic>> UpdateEmployeeExpenseStatus(
            UpdateEmployeeExpenseStatusRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@ClaimId", request.ClaimId);
                parameters.Add("@Status", request.Status);
                parameters.Add("@ApprovedBy", request.ApprovedBy);
                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_UpdateEmployeeExpenseStatus",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (result == null)
                {
                    return new ApiResponse<dynamic>
                    {
                        Status = 0,
                        Message = "No response received from database.",
                        Data = null,
                        Token = null
                    };
                }

                int status = (int)result.Status;
                string message = (string)result.Message;

                return new ApiResponse<dynamic>
                {
                    Status = status,
                    Message = message,
                    Data = status == 1 ? result : null,
                    Token = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = ex.Message,
                    Data = null,
                    Token = null
                };
            }
        }




    }
}
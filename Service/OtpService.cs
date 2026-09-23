using System.Data;
using System.Security.Cryptography;
using Dapper;
using Microsoft.Data.SqlClient;

namespace HRManagement.API.Service
{
    public class OtpService : IOtpService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        // public OtpService(
        //     HttpClient httpClient,
        //     IConfiguration configuration)
        // {
        //     _httpClient = httpClient;
        //     _configuration = configuration;
        //     _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        // }


        private readonly IRedisService _redis;

        public OtpService(
            HttpClient httpClient,
            IConfiguration configuration,
            IRedisService redis)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _redis = redis;

            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? string.Empty;
        }

        // get otp length
        public async Task<int> GetOtpLength()
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new Exception("Database connection string is not configured.");

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                "dbo.S_GetOTPLength",
                connection
            );
            command.CommandType = CommandType.StoredProcedure;
            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            return result != null && result != DBNull.Value
                ? Convert.ToInt32(result)
                : 4;
        }

        // Generate 4 Digit OTP


        public async Task<string> GenerateOtp()
        {
            int otpLength = await GetOtpLength();

            if (otpLength <= 0)
                throw new Exception("Invalid OTP length configured.");

            int min = (int)Math.Pow(10, otpLength - 1);
            int max = (int)Math.Pow(10, otpLength);

            return RandomNumberGenerator
                .GetInt32(min, max)
                .ToString();
        }


        // Send OTP SMS

        public async Task<string> SendOtp(
                string contactNo,
                string otp)
        {
            if (string.IsNullOrWhiteSpace(contactNo))
                throw new Exception(
                    "Contact number is required."
                );

            if (string.IsNullOrWhiteSpace(otp))
                throw new Exception(
                    "OTP is required."
                );

            var smsProvider =
                _configuration["SMSApiURL"];

            if (string.IsNullOrWhiteSpace(smsProvider))
            {
                throw new Exception(
                    "SMS API URL is not configured."
                );
            }

            // Remove special characters
            var cleanContactNo =
                new string(
                    contactNo
                        .Where(char.IsDigit)
                        .ToArray()
                );

            // Add India country code
            if (cleanContactNo.Length == 10)
            {
                cleanContactNo = "91" + cleanContactNo;
            }

            string message =
                $"Your OTP for password reset is: {otp}. " +
                $"Valid for 5 minutes. " +
                $"Do not share with anyone. " +
                $"Regards GRAVTT WEB TECHNOLOGIES";

            // Replace provider placeholders
            smsProvider =
                smsProvider.Replace(
                    "##U+0026##",
                    "&"
                );

            smsProvider =
                smsProvider.Replace(
                    "##ContactNo##",
                    Uri.EscapeDataString(
                        cleanContactNo
                    )
                );

            smsProvider =
                smsProvider.Replace(
                    "##Message##",
                    Uri.EscapeDataString(
                        message
                    )
                );

            try
            {


                using var cts =
                    new CancellationTokenSource(
                        TimeSpan.FromSeconds(30)
                    );

                var response =
                    await _httpClient.GetAsync(
                        smsProvider,
                        cts.Token
                    );

                var responseContent =
                    await response.Content
                        .ReadAsStringAsync();

                Console.WriteLine(
                    $"SMS HTTP Status: {(int)response.StatusCode}"
                );

                Console.WriteLine(
                    $"SMS Provider Response: {responseContent}"
                );

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        $"SMS provider returned HTTP " +
                        $"{(int)response.StatusCode}: " +
                        responseContent
                    );
                }

                return responseContent;
            }
            catch (TaskCanceledException)
            {
                throw new Exception(
                    "SMS provider request timed out."
                );
            }
            catch (HttpRequestException ex)
            {
                throw new Exception(
                    $"Unable to connect to SMS provider: {ex.Message}"
                );
            }
        }


        // Save OTP

        // public async Task<bool> SaveOtp(
        //     string contactNo,
        //     string otp)
        //  {
        //     var connectionString =
        //         _configuration.GetConnectionString(
        //             "DefaultConnection"
        //         );

        //     if (string.IsNullOrWhiteSpace(connectionString))
        //     {
        //         throw new Exception(
        //             "Database connection string is not configured."
        //         );
        //     }

        //     using var connection =
        //         new SqlConnection(connectionString);

        //     var result =
        //         await connection.QueryFirstOrDefaultAsync<dynamic>(
        //             "SP_InsertEmployeeOtp",
        //             new
        //             {
        //                 ContactNo = contactNo,
        //                 Otp = otp
        //             },
        //             commandType: CommandType.StoredProcedure
        //         );

        //     if (result == null)
        //     {
        //         return false;
        //     }

        //     return Convert.ToInt32(result.Status) == 1;
        // }


        public async Task<bool> SaveOtp(
    string contactNo,
    string otp)
        {
            try
            {
                var cleanContactNo =
                    new string(
                        contactNo
                            .Where(char.IsDigit)
                            .ToArray());

                if (cleanContactNo.Length == 12 &&
                    cleanContactNo.StartsWith("91"))
                {
                    cleanContactNo =
                        cleanContactNo.Substring(2);
                }

                if (cleanContactNo.Length != 10)
                {
                    return false;
                }

                var redisKey =
                    $"otp:{cleanContactNo}";

                await _redis.SetAsync(
                    redisKey,
                    otp,
                    TimeSpan.FromMinutes(5));

                return true;
            }
            catch
            {
                return false;
            }
        }


        // Verify OTP

        // public async Task<dynamic> VerifyOtp(
        // string contactNo,
        // string otp)
        // {
        //     var connectionString =
        //         _configuration.GetConnectionString(
        //             "DefaultConnection"
        //         );

        //     using var connection =
        //         new SqlConnection(connectionString);

        //     var result =
        //         await connection.QueryFirstOrDefaultAsync<dynamic>(
        //             "SP_VerifyEmployeeOtp",
        //             new
        //             {
        //                 ContactNo = contactNo,
        //                 Otp = otp
        //             },
        //             commandType: CommandType.StoredProcedure
        //         );

        //     return result;
        // }

        public async Task<dynamic> VerifyOtp(
    string contactNo,
    string otp)
        {
            var cleanContactNo =
                new string(
                    contactNo
                        .Where(char.IsDigit)
                        .ToArray());

            if (cleanContactNo.Length == 12 &&
                cleanContactNo.StartsWith("91"))
            {
                cleanContactNo =
                    cleanContactNo.Substring(2);
            }

            if (cleanContactNo.Length != 10)
            {
                return new
                {
                    Status = 0,
                    Message = "Invalid contact number."
                };
            }

            if (string.IsNullOrWhiteSpace(otp))
            {
                return new
                {
                    Status = 0,
                    Message = "OTP is required."
                };
            }

            var redisKey =
                $"otp:{cleanContactNo}";

            var savedOtp =
                await _redis.GetAsync<string>(redisKey);

            if (string.IsNullOrWhiteSpace(savedOtp))
            {
                return new
                {
                    Status = 0,
                    Message = "OTP expired or not found."
                };
            }

            if (!string.Equals(
                    savedOtp,
                    otp,
                    StringComparison.Ordinal))
            {
                return new
                {
                    Status = 0,
                    Message = "Invalid OTP."
                };
            }

            // OTP is valid.
            // Delete it so it cannot be reused.
            await _redis.RemoveAsync(redisKey);

            var employee =
                await FindEmployeeForOtpAsync(cleanContactNo);

            if (employee == null ||
                Convert.ToInt32(employee.Status) != 1)
            {
                return new
                {
                    Status = 0,
                    Message = "Employee details could not be found."
                };
            }

            var employeeValues =
                (IDictionary<string, object>)employee;

            if (!employeeValues.TryGetValue("UserId", out var userIdValue) ||
                !int.TryParse(Convert.ToString(userIdValue), out var userId) ||
                userId <= 0)
            {
                return new
                {
                    Status = 0,
                    Message = "Employee UserId was not returned by the database."
                };
            }

            return new
            {
                Status = 1,
                Message = "OTP verified successfully.",
                UserId = userId
            };
        }


        public async Task<bool> CheckEmployeeForOtp(
        string contactNo)
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "DefaultConnection"
                );

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception(
                    "Database connection string is not configured."
                );
            }

            using var connection =
                new SqlConnection(connectionString);

            var cleanContactNo =
                new string(contactNo.Where(char.IsDigit).ToArray());

            if (cleanContactNo.Length == 12 &&
                cleanContactNo.StartsWith("91"))
            {
                cleanContactNo = cleanContactNo[2..];
            }

            if (cleanContactNo.Length != 10)
            {
                return false;
            }

            var result =
                await FindEmployeeForOtpAsync(cleanContactNo, connection);

            return result != null && Convert.ToInt32(result.Status) == 1;
        }

        private async Task<dynamic?> FindEmployeeForOtpAsync(
            string contactNo,
            SqlConnection? existingConnection = null)
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception(
                    "Database connection string is not configured.");
            }

            var cleanContactNo =
                new string(contactNo.Where(char.IsDigit).ToArray());

            if (cleanContactNo.Length == 12 &&
                cleanContactNo.StartsWith("91"))
            {
                cleanContactNo = cleanContactNo[2..];
            }

            var contactNumbers = new[]
            {
                cleanContactNo,
                $"91{cleanContactNo}"
            };

            var connection = existingConnection ?? new SqlConnection(connectionString);
            var shouldDispose = existingConnection == null;

            try
            {
                foreach (var number in contactNumbers)
                {
                    var result =
                        await connection.QueryFirstOrDefaultAsync<dynamic>(
                            "SP_CheckEmployeeForOtp",
                            new
                            {
                                ContactNo = number
                            },
                            commandType: CommandType.StoredProcedure
                        );

                    if (result != null && Convert.ToInt32(result.Status) == 1)
                    {
                        return result;
                    }
                }

                return null;
            }
            finally
            {
                if (shouldDispose)
                {
                    await connection.DisposeAsync();
                }
            }
        }


        public async Task<dynamic> GetUserDetailsAfterOtp(
        int userId)
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "DefaultConnection"
                );

            using var connection =
                new SqlConnection(connectionString);

            var result =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_GetUserDetailsAfterOtp",
                    new
                    {
                        UserId = userId
                    },
                    commandType: CommandType.StoredProcedure
                );

            return result;
        }




        public async Task<dynamic> InsertOtpLoginHistory(
    int userId,
    string? ipAddress,
    string? deviceName,
    string? deviceType,
    string? browserName,
    string? operatingSystem)
        {
            var connectionString =
                _configuration.GetConnectionString(
                    "DefaultConnection"
                );

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception(
                    "Database connection string is not configured."
                );
            }

            using var connection =
                new SqlConnection(connectionString);

            var result =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SP_InsertOtpLoginHistory",
                    new
                    {
                        UserId = userId,
                        IPAddress = ipAddress,
                        DeviceName = deviceName,
                        DeviceType = deviceType,
                        BrowserName = browserName,
                        OperatingSystem = operatingSystem
                    },
                    commandType: CommandType.StoredProcedure
                );

            return result;
        }

    }
}
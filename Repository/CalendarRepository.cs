using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Calendar;
using HRManagement.API.Models.Common;

namespace HRManagement.API.Repository
{
    public class CalendarRepository : ICalendarRepository
    {
        private readonly DapperContext _context;

        public CalendarRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<CalendarEventItem>>> GetCalendarEventsAsync(GetCalendarEventsRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var now = DateTime.Now;
                var startDate = request.StartDate ?? new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                var endDate = request.EndDate ?? new DateTime(now.Year, now.Month, 1).AddMonths(2).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);

                var items = new List<CalendarEventItem>();

                var includeCustom = string.IsNullOrEmpty(request.Source) || request.Source.Equals("ALL", StringComparison.OrdinalIgnoreCase) || request.Source.Equals("CUSTOM", StringComparison.OrdinalIgnoreCase);
                var includeHolidays = string.IsNullOrEmpty(request.Source) || request.Source.Equals("ALL", StringComparison.OrdinalIgnoreCase) || request.Source.Equals("HOLIDAY", StringComparison.OrdinalIgnoreCase);
                var includeInterviews = string.IsNullOrEmpty(request.Source) || request.Source.Equals("ALL", StringComparison.OrdinalIgnoreCase) || request.Source.Equals("INTERVIEW", StringComparison.OrdinalIgnoreCase);

                // 1. Fetch Custom Events & Meetings
                if (includeCustom)
                {
                    var sql = new StringBuilder(@"
                        SELECT 
                            e.EventId AS Id,
                            e.Title,
                            e.Description,
                            e.StartDate,
                            e.EndDate,
                            e.IsAllDay,
                            e.Category,
                            e.Color,
                            e.Location,
                            e.MeetingLink,
                            e.ReminderMinutes,
                            e.ReminderSent,
                            e.CompanyId,
                            e.BranchId,
                            e.DepartmentId,
                            e.CreatedByEmployeeId,
                            e.CreatedByUserId,
                            e.CreatedByName,
                            'CUSTOM' AS SourceType,
                            CAST(e.EventId AS NVARCHAR(50)) AS EntityId,
                            1 AS CanEdit
                        FROM dbo.CalendarEventsApp e
                        WHERE e.IsDeleted = 0
                          AND e.StartDate <= @EndDate
                          AND e.EndDate >= @StartDate
                    ");

                    var parameters = new DynamicParameters();
                    parameters.Add("@StartDate", startDate);
                    parameters.Add("@EndDate", endDate);

                    if (!string.IsNullOrEmpty(request.Category) && !request.Category.Equals("ALL", StringComparison.OrdinalIgnoreCase))
                    {
                        sql.Append(" AND e.Category = @Category");
                        parameters.Add("@Category", request.Category);
                    }

                    if (request.CompanyId.HasValue && request.CompanyId.Value > 0)
                    {
                        sql.Append(" AND (e.CompanyId IS NULL OR e.CompanyId = @CompanyId)");
                        parameters.Add("@CompanyId", request.CompanyId.Value);
                    }

                    if (request.BranchId.HasValue && request.BranchId.Value > 0)
                    {
                        sql.Append(" AND (e.BranchId IS NULL OR e.BranchId = @BranchId)");
                        parameters.Add("@BranchId", request.BranchId.Value);
                    }

                    sql.Append(" ORDER BY e.StartDate ASC");

                    var customEvents = (await connection.QueryAsync<CalendarEventItem>(sql.ToString(), parameters)).ToList();

                    if (customEvents.Count > 0)
                    {
                        var eventIds = customEvents.Select(e => e.Id).ToList();
                        var attendeesSql = @"
                            SELECT 
                                AttendeeId,
                                EventId,
                                EmployeeId,
                                EmployeeName,
                                Email,
                                Status,
                                CreatedDate
                            FROM dbo.CalendarAttendeesApp
                            WHERE EventId IN @EventIds
                        ";

                        var attendees = (await connection.QueryAsync<CalendarAttendeeItem>(attendeesSql, new { EventIds = eventIds })).ToList();
                        var attendeeLookup = attendees.ToLookup(a => a.EventId);

                        foreach (var evt in customEvents)
                        {
                            evt.Attendees = attendeeLookup[evt.Id].ToList();
                        }
                    }

                    items.AddRange(customEvents);
                }

                // 2. Fetch Company / Branch Holidays
                if (includeHolidays)
                {
                    try
                    {
                        var holidaySql = @"
                            SELECT 
                                HolidayId,
                                HolidayName,
                                HolidayDate,
                                HolidayType
                            FROM dbo.HolidayApp
                            WHERE IsActive = 1
                              AND HolidayDate BETWEEN @StartDate AND @EndDate
                        ";

                        var hParams = new DynamicParameters();
                        hParams.Add("@StartDate", startDate.Date);
                        hParams.Add("@EndDate", endDate.Date);

                        var holidays = await connection.QueryAsync<dynamic>(holidaySql, hParams);

                        foreach (var h in holidays)
                        {
                            DateTime hDate = Convert.ToDateTime(h.HolidayDate);
                            items.Add(new CalendarEventItem
                            {
                                Id = 1000000 + (int)h.HolidayId,
                                Title = $"🎉 Holiday: {h.HolidayName}",
                                Description = $"Official Company Holiday ({h.HolidayType ?? "Public"})",
                                StartDate = hDate.Date,
                                EndDate = hDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59),
                                IsAllDay = true,
                                Category = "HOLIDAY",
                                Color = "#10b981", // Emerald Green
                                Location = "All Offices",
                                SourceType = "HOLIDAY",
                                EntityId = $"holiday-{h.HolidayId}",
                                CanEdit = false,
                                Attendees = new List<CalendarAttendeeItem>()
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Calendar] Error loading holidays: {ex.Message}");
                    }
                }

                // 3. Fetch Candidate Interviews
                if (includeInterviews)
                {
                    try
                    {
                        var interviewSql = @"
                            SELECT 
                                CandidateInterviewId,
                                CandidateName,
                                PositionAppliedFor,
                                InterviewDate,
                                InterviewTime,
                                CurrentStage,
                                InterviewStatus
                            FROM dbo.CandidateInterviewApp
                            WHERE IsActive = 1
                              AND InterviewDate BETWEEN @StartDate AND @EndDate
                        ";

                        var iParams = new DynamicParameters();
                        iParams.Add("@StartDate", startDate.Date);
                        iParams.Add("@EndDate", endDate.Date);

                        var interviews = await connection.QueryAsync<dynamic>(interviewSql, iParams);

                        foreach (var iv in interviews)
                        {
                            DateTime iDate = Convert.ToDateTime(iv.InterviewDate);
                            if (iv.InterviewTime != null)
                            {
                                TimeSpan time = (TimeSpan)iv.InterviewTime;
                                iDate = iDate.Date.Add(time);
                            }

                            items.Add(new CalendarEventItem
                            {
                                Id = 2000000 + (int)iv.CandidateInterviewId,
                                Title = $"💼 Interview: {iv.CandidateName} ({iv.PositionAppliedFor})",
                                Description = $"Stage: {iv.CurrentStage ?? "Round 1"} | Status: {iv.InterviewStatus ?? "Scheduled"}",
                                StartDate = iDate,
                                EndDate = iDate.AddHours(1),
                                IsAllDay = false,
                                Category = "INTERVIEW",
                                Color = "#f59e0b", // Amber
                                Location = "HR Interview Room / Online",
                                SourceType = "INTERVIEW",
                                EntityId = $"interview-{iv.CandidateInterviewId}",
                                CanEdit = false,
                                Attendees = new List<CalendarAttendeeItem>()
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Calendar] Error loading candidate interviews: {ex.Message}");
                    }
                }

                items = items.OrderBy(x => x.StartDate).ToList();

                return new ApiResponse<List<CalendarEventItem>>
                {
                    Status = 1,
                    Message = "Calendar events fetched successfully.",
                    Data = items
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CalendarEventItem>>
                {
                    Status = 0,
                    Message = $"Failed to fetch calendar events: {ex.Message}",
                    Data = new List<CalendarEventItem>()
                };
            }
        }

        public async Task<ApiResponse<CalendarEventItem>> CreateCalendarEventAsync(CreateCalendarEventRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    return new ApiResponse<CalendarEventItem>
                    {
                        Status = 0,
                        Message = "Event title is required.",
                        Data = null
                    };
                }

                // Adjust end date if needed
                if (request.EndDate <= request.StartDate)
                {
                    request.EndDate = request.IsAllDay 
                        ? request.StartDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59)
                        : request.StartDate.AddHours(1);
                }

                using var connection = _context.CreateConnection();

                var insertEventSql = @"
                    INSERT INTO dbo.CalendarEventsApp (
                        Title, Description, StartDate, EndDate, IsAllDay, Category, Color,
                        Location, MeetingLink, ReminderMinutes, ReminderSent,
                        CompanyId, BranchId, DepartmentId,
                        CreatedByEmployeeId, CreatedByUserId, CreatedByName,
                        IsActive, IsDeleted, CreatedDate
                    ) VALUES (
                        @Title, @Description, @StartDate, @EndDate, @IsAllDay, @Category, @Color,
                        @Location, @MeetingLink, @ReminderMinutes, 0,
                        @CompanyId, @BranchId, @DepartmentId,
                        @CreatedByEmployeeId, @CreatedByUserId, @CreatedByName,
                        1, 0, GETDATE()
                    );
                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                ";

                var eventId = await connection.ExecuteScalarAsync<int>(insertEventSql, new
                {
                    Title = request.Title.Trim(),
                    Description = request.Description?.Trim(),
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    IsAllDay = request.IsAllDay,
                    Category = string.IsNullOrWhiteSpace(request.Category) ? "MEETING" : request.Category.ToUpperInvariant(),
                    Color = string.IsNullOrWhiteSpace(request.Color) ? "#6366f1" : request.Color,
                    Location = request.Location?.Trim(),
                    MeetingLink = request.MeetingLink?.Trim(),
                    ReminderMinutes = request.ReminderMinutes ?? 15,
                    CompanyId = request.CompanyId,
                    BranchId = request.BranchId,
                    DepartmentId = request.DepartmentId,
                    CreatedByEmployeeId = request.CreatedByEmployeeId,
                    CreatedByUserId = request.CreatedByUserId,
                    CreatedByName = request.CreatedByName ?? "Organizer"
                });

                var attendees = new List<CalendarAttendeeItem>();

                // Add Attendees if provided
                if (request.AttendeeEmployeeIds != null && request.AttendeeEmployeeIds.Count > 0)
                {
                    var empSql = @"
                        SELECT EmployeeId, FirstName, MiddleName, LastName, Email, EmployeeCode
                        FROM dbo.Employees
                        WHERE EmployeeId IN @EmpIds AND IsActive = 1
                    ";

                    var employees = (await connection.QueryAsync<dynamic>(empSql, new { EmpIds = request.AttendeeEmployeeIds })).ToList();

                    foreach (var emp in employees)
                    {
                        string fn = (string?)emp.FirstName ?? "";
                        string mn = (string?)emp.MiddleName ?? "";
                        string ln = (string?)emp.LastName ?? "";
                        string fullName = $"{fn} {mn} {ln}".Replace("  ", " ").Trim();
                        if (string.IsNullOrWhiteSpace(fullName)) fullName = (string?)emp.Email ?? $"Employee #{emp.EmployeeId}";

                        string? email = (string?)emp.Email;

                        var insertAttendeeSql = @"
                            INSERT INTO dbo.CalendarAttendeesApp (
                                EventId, EmployeeId, EmployeeName, Email, Status, CreatedDate
                            ) VALUES (
                                @EventId, @EmployeeId, @EmployeeName, @Email, 'PENDING', GETDATE()
                            );
                            SELECT CAST(SCOPE_IDENTITY() AS INT);
                        ";

                        var attendeeId = await connection.ExecuteScalarAsync<int>(insertAttendeeSql, new
                        {
                            EventId = eventId,
                            EmployeeId = (int)emp.EmployeeId,
                            EmployeeName = fullName,
                            Email = email
                        });

                        attendees.Add(new CalendarAttendeeItem
                        {
                            AttendeeId = attendeeId,
                            EventId = eventId,
                            EmployeeId = (int)emp.EmployeeId,
                            EmployeeName = fullName,
                            Email = email,
                            Status = "PENDING",
                            CreatedDate = DateTime.Now
                        });

                        // Dispatch In-App Notification into EmployeeNotificationsApp
                        try
                        {
                            var notifSql = @"
                                INSERT INTO dbo.EmployeeNotificationsApp (
                                    EmployeeId, Title, Message, NotificationType, ReferenceId, ReferenceType, IsRead, CreatedDate
                                ) VALUES (
                                    @EmployeeId, @Title, @Message, 'CALENDAR_INVITE', @ReferenceId, 'CalendarEvent', 0, GETDATE()
                                );
                            ";

                            string timeStr = request.IsAllDay ? "All Day" : request.StartDate.ToString("dd MMM yyyy, hh:mm tt");
                            string locationStr = !string.IsNullOrWhiteSpace(request.MeetingLink) ? $"Link: {request.MeetingLink}" : (!string.IsNullOrWhiteSpace(request.Location) ? $"Location: {request.Location}" : "Online/Office");

                            await connection.ExecuteAsync(notifSql, new
                            {
                                EmployeeId = (int)emp.EmployeeId,
                                Title = $"📅 Meeting Invite: {request.Title}",
                                Message = $"You have been invited to \"{request.Title}\" ({timeStr}). {locationStr}",
                                ReferenceId = eventId
                            });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Calendar] Notification error for employee {emp.EmployeeId}: {ex.Message}");
                        }
                    }
                }

                // Add External Attendees if provided
                if (request.ExternalAttendees != null && request.ExternalAttendees.Count > 0)
                {
                    foreach (var ext in request.ExternalAttendees)
                    {
                        if (string.IsNullOrWhiteSpace(ext.Email) && string.IsNullOrWhiteSpace(ext.Name)) continue;
                        string extEmail = (ext.Email ?? string.Empty).Trim();
                        string extName = !string.IsNullOrWhiteSpace(ext.Name) ? ext.Name.Trim() : extEmail;

                        var insertAttendeeSql = @"
                            INSERT INTO dbo.CalendarAttendeesApp (
                                EventId, EmployeeId, EmployeeName, Email, Status, CreatedDate
                            ) VALUES (
                                @EventId, NULL, @EmployeeName, @Email, 'PENDING', GETDATE()
                            );
                            SELECT CAST(SCOPE_IDENTITY() AS INT);
                        ";

                        var attendeeId = await connection.ExecuteScalarAsync<int>(insertAttendeeSql, new
                        {
                            EventId = eventId,
                            EmployeeName = extName,
                            Email = extEmail
                        });

                        attendees.Add(new CalendarAttendeeItem
                        {
                            AttendeeId = attendeeId,
                            EventId = eventId,
                            EmployeeId = null,
                            EmployeeName = extName,
                            Email = extEmail,
                            Status = "PENDING",
                            CreatedDate = DateTime.Now
                        });
                    }
                }

                // Add raw AttendeeEmails if provided
                if (request.AttendeeEmails != null && request.AttendeeEmails.Count > 0)
                {
                    foreach (var rawEmail in request.AttendeeEmails)
                    {
                        if (string.IsNullOrWhiteSpace(rawEmail)) continue;
                        var cleanEmail = rawEmail.Trim();
                        if (attendees.Any(a => string.Equals(a.Email, cleanEmail, StringComparison.OrdinalIgnoreCase))) continue;

                        var insertAttendeeSql = @"
                            INSERT INTO dbo.CalendarAttendeesApp (
                                EventId, EmployeeId, EmployeeName, Email, Status, CreatedDate
                            ) VALUES (
                                @EventId, NULL, @EmployeeName, @Email, 'PENDING', GETDATE()
                            );
                            SELECT CAST(SCOPE_IDENTITY() AS INT);
                        ";

                        var attendeeId = await connection.ExecuteScalarAsync<int>(insertAttendeeSql, new
                        {
                            EventId = eventId,
                            EmployeeName = cleanEmail,
                            Email = cleanEmail
                        });

                        attendees.Add(new CalendarAttendeeItem
                        {
                            AttendeeId = attendeeId,
                            EventId = eventId,
                            EmployeeId = null,
                            EmployeeName = cleanEmail,
                            Email = cleanEmail,
                            Status = "PENDING",
                            CreatedDate = DateTime.Now
                        });
                    }
                }

                var createdEvent = new CalendarEventItem
                {
                    Id = eventId,
                    Title = request.Title.Trim(),
                    Description = request.Description?.Trim(),
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    IsAllDay = request.IsAllDay,
                    Category = request.Category ?? "MEETING",
                    Color = request.Color ?? "#6366f1",
                    Location = request.Location?.Trim(),
                    MeetingLink = request.MeetingLink?.Trim(),
                    ReminderMinutes = request.ReminderMinutes,
                    CompanyId = request.CompanyId,
                    BranchId = request.BranchId,
                    DepartmentId = request.DepartmentId,
                    CreatedByEmployeeId = request.CreatedByEmployeeId,
                    CreatedByUserId = request.CreatedByUserId,
                    CreatedByName = request.CreatedByName,
                    SourceType = "CUSTOM",
                    EntityId = eventId.ToString(),
                    CanEdit = true,
                    Attendees = attendees
                };

                return new ApiResponse<CalendarEventItem>
                {
                    Status = 1,
                    Message = "Calendar event created successfully.",
                    Data = createdEvent
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<CalendarEventItem>
                {
                    Status = 0,
                    Message = $"Failed to create calendar event: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<CalendarEventItem>> UpdateCalendarEventAsync(int eventId, CreateCalendarEventRequest request)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var updateSql = @"
                    UPDATE dbo.CalendarEventsApp
                    SET Title = @Title,
                        Description = @Description,
                        StartDate = @StartDate,
                        EndDate = @EndDate,
                        IsAllDay = @IsAllDay,
                        Category = @Category,
                        Color = @Color,
                        Location = @Location,
                        MeetingLink = @MeetingLink,
                        ReminderMinutes = @ReminderMinutes,
                        CompanyId = @CompanyId,
                        BranchId = @BranchId,
                        DepartmentId = @DepartmentId,
                        ModifiedDate = GETDATE()
                    WHERE EventId = @EventId AND IsDeleted = 0
                ";

                var rows = await connection.ExecuteAsync(updateSql, new
                {
                    EventId = eventId,
                    Title = request.Title.Trim(),
                    Description = request.Description?.Trim(),
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    IsAllDay = request.IsAllDay,
                    Category = string.IsNullOrWhiteSpace(request.Category) ? "MEETING" : request.Category.ToUpperInvariant(),
                    Color = string.IsNullOrWhiteSpace(request.Color) ? "#6366f1" : request.Color,
                    Location = request.Location?.Trim(),
                    MeetingLink = request.MeetingLink?.Trim(),
                    ReminderMinutes = request.ReminderMinutes ?? 15,
                    CompanyId = request.CompanyId,
                    BranchId = request.BranchId,
                    DepartmentId = request.DepartmentId
                });

                if (rows == 0)
                {
                    return new ApiResponse<CalendarEventItem>
                    {
                        Status = 0,
                        Message = "Event not found or has been removed.",
                        Data = null
                    };
                }

                // If attendees provided, update attendees
                var attendees = new List<CalendarAttendeeItem>();
                if (request.AttendeeEmployeeIds != null || request.ExternalAttendees != null || request.AttendeeEmails != null)
                {
                    await connection.ExecuteAsync("DELETE FROM dbo.CalendarAttendeesApp WHERE EventId = @EventId", new { EventId = eventId });

                    if (request.AttendeeEmployeeIds != null && request.AttendeeEmployeeIds.Count > 0)
                    {
                        var empSql = @"
                            SELECT EmployeeId, FirstName, MiddleName, LastName, Email, EmployeeCode
                            FROM dbo.Employees
                            WHERE EmployeeId IN @EmpIds AND IsActive = 1
                        ";

                        var employees = (await connection.QueryAsync<dynamic>(empSql, new { EmpIds = request.AttendeeEmployeeIds })).ToList();

                        foreach (var emp in employees)
                        {
                            string fn = (string?)emp.FirstName ?? "";
                            string mn = (string?)emp.MiddleName ?? "";
                            string ln = (string?)emp.LastName ?? "";
                            string fullName = $"{fn} {mn} {ln}".Replace("  ", " ").Trim();
                            if (string.IsNullOrWhiteSpace(fullName)) fullName = (string?)emp.Email ?? $"Employee #{emp.EmployeeId}";

                            string? email = (string?)emp.Email;

                            var insertAttendeeSql = @"
                                INSERT INTO dbo.CalendarAttendeesApp (
                                    EventId, EmployeeId, EmployeeName, Email, Status, CreatedDate
                                ) VALUES (
                                    @EventId, @EmployeeId, @EmployeeName, @Email, 'PENDING', GETDATE()
                                );
                                SELECT CAST(SCOPE_IDENTITY() AS INT);
                            ";

                            var attendeeId = await connection.ExecuteScalarAsync<int>(insertAttendeeSql, new
                            {
                                EventId = eventId,
                                EmployeeId = (int)emp.EmployeeId,
                                EmployeeName = fullName,
                                Email = email
                            });

                            attendees.Add(new CalendarAttendeeItem
                            {
                                AttendeeId = attendeeId,
                                EventId = eventId,
                                EmployeeId = (int)emp.EmployeeId,
                                EmployeeName = fullName,
                                Email = email,
                                Status = "PENDING"
                            });

                            // Notify attendee of update
                            try
                            {
                                var notifSql = @"
                                    INSERT INTO dbo.EmployeeNotificationsApp (
                                        EmployeeId, Title, Message, NotificationType, ReferenceId, ReferenceType, IsRead, CreatedDate
                                    ) VALUES (
                                        @EmployeeId, @Title, @Message, 'CALENDAR_UPDATE', @ReferenceId, 'CalendarEvent', 0, GETDATE()
                                    );
                                ";

                                string timeStr = request.IsAllDay ? "All Day" : request.StartDate.ToString("dd MMM yyyy, hh:mm tt");

                                await connection.ExecuteAsync(notifSql, new
                                {
                                    EmployeeId = (int)emp.EmployeeId,
                                    Title = $"🔄 Meeting Rescheduled: {request.Title}",
                                    Message = $"Meeting \"{request.Title}\" has been rescheduled to {timeStr}.",
                                    ReferenceId = eventId
                                });
                            }
                            catch { }
                        }
                    }

                    // Add External Attendees if provided
                    if (request.ExternalAttendees != null && request.ExternalAttendees.Count > 0)
                    {
                        foreach (var ext in request.ExternalAttendees)
                        {
                            if (string.IsNullOrWhiteSpace(ext.Email) && string.IsNullOrWhiteSpace(ext.Name)) continue;
                            string extEmail = (ext.Email ?? string.Empty).Trim();
                            string extName = !string.IsNullOrWhiteSpace(ext.Name) ? ext.Name.Trim() : extEmail;

                            var insertAttendeeSql = @"
                                INSERT INTO dbo.CalendarAttendeesApp (
                                    EventId, EmployeeId, EmployeeName, Email, Status, CreatedDate
                                ) VALUES (
                                    @EventId, NULL, @EmployeeName, @Email, 'PENDING', GETDATE()
                                );
                                SELECT CAST(SCOPE_IDENTITY() AS INT);
                            ";

                            var attendeeId = await connection.ExecuteScalarAsync<int>(insertAttendeeSql, new
                            {
                                EventId = eventId,
                                EmployeeName = extName,
                                Email = extEmail
                            });

                            attendees.Add(new CalendarAttendeeItem
                            {
                                AttendeeId = attendeeId,
                                EventId = eventId,
                                EmployeeId = null,
                                EmployeeName = extName,
                                Email = extEmail,
                                Status = "PENDING"
                            });
                        }
                    }

                    // Add raw AttendeeEmails if provided
                    if (request.AttendeeEmails != null && request.AttendeeEmails.Count > 0)
                    {
                        foreach (var rawEmail in request.AttendeeEmails)
                        {
                            if (string.IsNullOrWhiteSpace(rawEmail)) continue;
                            var cleanEmail = rawEmail.Trim();
                            if (attendees.Any(a => string.Equals(a.Email, cleanEmail, StringComparison.OrdinalIgnoreCase))) continue;

                            var insertAttendeeSql = @"
                                INSERT INTO dbo.CalendarAttendeesApp (
                                    EventId, EmployeeId, EmployeeName, Email, Status, CreatedDate
                                ) VALUES (
                                    @EventId, NULL, @EmployeeName, @Email, 'PENDING', GETDATE()
                                );
                                SELECT CAST(SCOPE_IDENTITY() AS INT);
                            ";

                            var attendeeId = await connection.ExecuteScalarAsync<int>(insertAttendeeSql, new
                            {
                                EventId = eventId,
                                EmployeeName = cleanEmail,
                                Email = cleanEmail
                            });

                            attendees.Add(new CalendarAttendeeItem
                            {
                                AttendeeId = attendeeId,
                                EventId = eventId,
                                EmployeeId = null,
                                EmployeeName = cleanEmail,
                                Email = cleanEmail,
                                Status = "PENDING"
                            });
                        }
                    }
                }

                var updated = new CalendarEventItem
                {
                    Id = eventId,
                    Title = request.Title,
                    Description = request.Description,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    IsAllDay = request.IsAllDay,
                    Category = request.Category ?? "MEETING",
                    Color = request.Color ?? "#6366f1",
                    Location = request.Location,
                    MeetingLink = request.MeetingLink,
                    ReminderMinutes = request.ReminderMinutes,
                    CompanyId = request.CompanyId,
                    BranchId = request.BranchId,
                    DepartmentId = request.DepartmentId,
                    Attendees = attendees,
                    SourceType = "CUSTOM",
                    CanEdit = true
                };

                return new ApiResponse<CalendarEventItem>
                {
                    Status = 1,
                    Message = "Calendar event updated successfully.",
                    Data = updated
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<CalendarEventItem>
                {
                    Status = 0,
                    Message = $"Failed to update calendar event: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteCalendarEventAsync(int eventId, int? employeeId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var sql = @"
                    UPDATE dbo.CalendarEventsApp
                    SET IsDeleted = 1,
                        DeletedDate = GETDATE(),
                        ModifiedDate = GETDATE()
                    WHERE EventId = @EventId
                ";

                var rows = await connection.ExecuteAsync(sql, new { EventId = eventId });

                return new ApiResponse<bool>
                {
                    Status = rows > 0 ? 1 : 0,
                    Message = rows > 0 ? "Event removed from calendar." : "Event not found.",
                    Data = rows > 0
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Status = 0,
                    Message = $"Failed to delete event: {ex.Message}",
                    Data = false
                };
            }
        }

        public async Task<ApiResponse<List<CalendarAlertItem>>> GetUpcomingAlertsAsync(int? employeeId, int? companyId, int? branchId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                // Fetch events starting between 15 minutes ago and next 24 hours
                var sql = @"
                    SELECT 
                        e.EventId,
                        e.Title,
                        e.Category,
                        e.StartDate,
                        e.Location,
                        e.MeetingLink,
                        e.Description,
                        DATEDIFF(MINUTE, GETDATE(), e.StartDate) AS MinutesUntil
                    FROM dbo.CalendarEventsApp e
                    WHERE e.IsDeleted = 0
                      AND e.StartDate >= DATEADD(MINUTE, -15, GETDATE())
                      AND e.StartDate <= DATEADD(HOUR, 24, GETDATE())
                    ORDER BY e.StartDate ASC
                ";

                var rows = (await connection.QueryAsync<dynamic>(sql)).ToList();

                var alerts = rows.Select(r => new CalendarAlertItem
                {
                    Id = $"alert-{r.EventId}",
                    EventId = (int)r.EventId,
                    Title = (string)r.Title,
                    Category = (string)(r.Category ?? "MEETING"),
                    StartDate = Convert.ToDateTime(r.StartDate),
                    MinutesUntil = (int)r.MinutesUntil,
                    Location = (string?)r.Location,
                    MeetingLink = (string?)r.MeetingLink,
                    Description = (string?)r.Description
                }).ToList();

                return new ApiResponse<List<CalendarAlertItem>>
                {
                    Status = 1,
                    Message = "Upcoming alerts fetched successfully.",
                    Data = alerts
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CalendarAlertItem>>
                {
                    Status = 0,
                    Message = $"Failed to get alerts: {ex.Message}",
                    Data = new List<CalendarAlertItem>()
                };
            }
        }

        public async Task<string> ExportIcsCalendarAsync(int eventId)
        {
            try
            {
                using var connection = _context.CreateConnection();
                var evt = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
                    SELECT EventId, Title, Description, StartDate, EndDate, IsAllDay, Location, MeetingLink
                    FROM dbo.CalendarEventsApp
                    WHERE EventId = @EventId AND IsDeleted = 0
                ", new { EventId = eventId });

                if (evt == null) return string.Empty;

                DateTime start = Convert.ToDateTime(evt.StartDate);
                DateTime end = Convert.ToDateTime(evt.EndDate);

                var sb = new StringBuilder();
                sb.AppendLine("BEGIN:VCALENDAR");
                sb.AppendLine("VERSION:2.0");
                sb.AppendLine("PRODID:-//HRMS Calendar//EN");
                sb.AppendLine("CALSCALE:GREGORIAN");
                sb.AppendLine("METHOD:PUBLISH");
                sb.AppendLine("BEGIN:VEVENT");
                sb.AppendLine($"UID:hrms-event-{evt.EventId}@{DateTime.UtcNow.Ticks}");
                sb.AppendLine($"DTSTAMP:{DateTime.UtcNow:yyyyMMddTHHmmssZ}");
                if ((bool)evt.IsAllDay)
                {
                    sb.AppendLine($"DTSTART;VALUE=DATE:{start:yyyyMMdd}");
                    sb.AppendLine($"DTEND;VALUE=DATE:{end:yyyyMMdd}");
                }
                else
                {
                    sb.AppendLine($"DTSTART:{start.ToUniversalTime():yyyyMMddTHHmmssZ}");
                    sb.AppendLine($"DTEND:{end.ToUniversalTime():yyyyMMddTHHmmssZ}");
                }
                sb.AppendLine($"SUMMARY:{evt.Title}");
                if (!string.IsNullOrEmpty((string?)evt.Description))
                {
                    sb.AppendLine($"DESCRIPTION:{evt.Description.ToString().Replace("\r\n", "\\n").Replace("\n", "\\n")}");
                }
                if (!string.IsNullOrEmpty((string?)evt.Location))
                {
                    sb.AppendLine($"LOCATION:{evt.Location}");
                }
                if (!string.IsNullOrEmpty((string?)evt.MeetingLink))
                {
                    sb.AppendLine($"URL:{evt.MeetingLink}");
                }
                sb.AppendLine("STATUS:CONFIRMED");
                sb.AppendLine("END:VEVENT");
                sb.AppendLine("END:VCALENDAR");

                return sb.ToString();
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}

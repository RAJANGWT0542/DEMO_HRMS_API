using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using HRManagement.API.AI.Authorization;
using HRManagement.API.AI.Models;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Calendar;

namespace HRManagement.API.AI.Tools
{
    public class HrmsCalendarTools
    {
        private readonly ICalendarRepository _calendarRepository;
        private readonly HrmsAuthorizationService _authService;

        public HrmsCalendarTools(
            ICalendarRepository calendarRepository,
            HrmsAuthorizationService authService)
        {
            _calendarRepository = calendarRepository;
            _authService = authService;
        }

        public List<ToolDefinition> GetTools()
        {
            return new List<ToolDefinition>
            {
                new ToolDefinition
                {
                    Name = "get_calendar_events",
                    Description = "Retrieve all scheduled calendar items including meetings, calls, corporate events, company holidays, reminders, and candidate interviews. Leave category and source as 'ALL' unless the user explicitly asks to filter to only one type.",
                    ParametersSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            startDate = new { type = "string", description = "Filter start date (YYYY-MM-DD)" },
                            endDate = new { type = "string", description = "Filter end date (YYYY-MM-DD)" },
                            category = new { type = "string", description = "Default 'ALL'. Only filter ('MEETING', 'EVENT', 'HOLIDAY', 'INTERVIEW', 'REMINDER') if the user explicitly asks for a single category." },
                            source = new { type = "string", description = "Default 'ALL'. Only filter ('CUSTOM', 'HOLIDAY', 'INTERVIEW') if the user explicitly asks for a single source." }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        DateTime? sDate = null;
                        if (input.TryGetProperty("startDate", out var sProp) && DateTime.TryParse(sProp.GetString(), out var parsedStart))
                        {
                            sDate = parsedStart;
                        }

                        DateTime? eDate = null;
                        if (input.TryGetProperty("endDate", out var eProp) && DateTime.TryParse(eProp.GetString(), out var parsedEnd))
                        {
                            eDate = parsedEnd.TimeOfDay == TimeSpan.Zero
                                ? parsedEnd.Date.AddHours(23).AddMinutes(59).AddSeconds(59)
                                : parsedEnd;
                        }

                        string? cat = input.TryGetProperty("category", out var cProp) ? cProp.GetString() : null;
                        string? src = input.TryGetProperty("source", out var srcProp) ? srcProp.GetString() : null;

                        var res = await _calendarRepository.GetCalendarEventsAsync(new GetCalendarEventsRequest
                        {
                            StartDate = sDate,
                            EndDate = eDate,
                            Category = cat,
                            Source = src,
                            EmployeeId = context.IntEmployeeId > 0 ? context.IntEmployeeId : null
                        });

                        return JsonSerializer.Serialize(res);
                    }
                },
                new ToolDefinition
                {
                    Name = "create_calendar_event",
                    Description = "Schedule a new meeting, event, or reminder with date/time, attendees, meeting link, and in-app notifications.",
                    ParametersSchema = new
                    {
                        type = "object",
                        required = new[] { "title", "startDate", "endDate" },
                        properties = new
                        {
                            title = new { type = "string", description = "Title of the meeting or event" },
                            startDate = new { type = "string", description = "Start date & time (ISO format YYYY-MM-DDTHH:mm:ss)" },
                            endDate = new { type = "string", description = "End date & time (ISO format YYYY-MM-DDTHH:mm:ss)" },
                            category = new { type = "string", description = "Category: 'MEETING', 'EVENT', 'CALL', 'TRAINING', 'REMINDER'" },
                            location = new { type = "string", description = "Location or room" },
                            meetingLink = new { type = "string", description = "Google Meet, Zoom, or Teams URL" },
                            description = new { type = "string", description = "Description or meeting agenda" },
                            attendeeEmployeeIds = new { type = "array", items = new { type = "integer" }, description = "List of Employee IDs to invite" }
                        }
                    },
                    CanExecute = _ => true,
                    ExecuteAsync = async (input, context) =>
                    {
                        string title = input.GetProperty("title").GetString() ?? "New Meeting";
                        DateTime start = DateTime.Parse(input.GetProperty("startDate").GetString()!);
                        DateTime end = DateTime.Parse(input.GetProperty("endDate").GetString()!);

                        string category = input.TryGetProperty("category", out var catProp) ? (catProp.GetString() ?? "MEETING") : "MEETING";
                        string? loc = input.TryGetProperty("location", out var locProp) ? locProp.GetString() : null;
                        string? link = input.TryGetProperty("meetingLink", out var linkProp) ? linkProp.GetString() : null;
                        string? desc = input.TryGetProperty("description", out var descProp) ? descProp.GetString() : null;

                        List<int>? attendeeIds = null;
                        if (input.TryGetProperty("attendeeEmployeeIds", out var attProp) && attProp.ValueKind == JsonValueKind.Array)
                        {
                            attendeeIds = new List<int>();
                            foreach (var elem in attProp.EnumerateArray())
                            {
                                if (elem.TryGetInt32(out var id)) attendeeIds.Add(id);
                            }
                        }

                        var res = await _calendarRepository.CreateCalendarEventAsync(new CreateCalendarEventRequest
                        {
                            Title = title,
                            StartDate = start,
                            EndDate = end,
                            Category = category,
                            Location = loc,
                            MeetingLink = link,
                            Description = desc,
                            CreatedByEmployeeId = context.IntEmployeeId > 0 ? context.IntEmployeeId : null,
                            CreatedByUserId = context.UserId,
                            CreatedByName = !string.IsNullOrWhiteSpace(context.UserName) ? context.UserName : "HR / User",
                            AttendeeEmployeeIds = attendeeIds
                        });

                        return JsonSerializer.Serialize(res);
                    }
                }
            };
        }
    }
}

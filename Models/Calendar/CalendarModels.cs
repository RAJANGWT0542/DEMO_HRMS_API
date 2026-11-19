using System;
using System.Collections.Generic;

namespace HRManagement.API.Models.Calendar
{
    public class CalendarAttendeeItem
    {
        public int AttendeeId { get; set; }
        public int EventId { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Email { get; set; }
        public string Status { get; set; } = "PENDING"; // PENDING, ACCEPTED, DECLINED
        public DateTime? CreatedDate { get; set; }
        public bool IsExternal => !EmployeeId.HasValue || EmployeeId.Value <= 0;
    }

    public class ExternalAttendeeItem
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
    }

    public class CalendarEventItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsAllDay { get; set; }
        public string Category { get; set; } = "MEETING"; // MEETING, EVENT, CALL, INTERVIEW, TRAINING, REMINDER, HOLIDAY
        public string Color { get; set; } = "#6366f1";
        public string? Location { get; set; }
        public string? MeetingLink { get; set; }
        public int? ReminderMinutes { get; set; } = 15;
        public bool ReminderSent { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? CreatedByEmployeeId { get; set; }
        public int? CreatedByUserId { get; set; }
        public string? CreatedByName { get; set; }
        public string SourceType { get; set; } = "CUSTOM"; // CUSTOM, HOLIDAY, INTERVIEW
        public string? EntityId { get; set; }
        public bool CanEdit { get; set; } = true;
        public List<CalendarAttendeeItem> Attendees { get; set; } = new();
    }

    public class CreateCalendarEventRequest
    {
        public int? EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsAllDay { get; set; }
        public string Category { get; set; } = "MEETING";
        public string? Color { get; set; }
        public string? Location { get; set; }
        public string? MeetingLink { get; set; }
        public int? ReminderMinutes { get; set; } = 15;
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? CreatedByEmployeeId { get; set; }
        public int? CreatedByUserId { get; set; }
        public string? CreatedByName { get; set; }
        public List<int>? AttendeeEmployeeIds { get; set; }
        public List<string>? AttendeeEmails { get; set; }
        public List<ExternalAttendeeItem>? ExternalAttendees { get; set; }
        public bool ForceIfConflict { get; set; } = false;
    }

    public class GetCalendarEventsRequest
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Category { get; set; }
        public string? Source { get; set; } // ALL, CUSTOM, HOLIDAY, INTERVIEW
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? EmployeeId { get; set; }
    }

    public class CalendarAlertItem
    {
        public string Id { get; set; } = string.Empty;
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = "MEETING";
        public DateTime StartDate { get; set; }
        public int MinutesUntil { get; set; }
        public string? Location { get; set; }
        public string? MeetingLink { get; set; }
        public string? Description { get; set; }
    }

    public class CalendarConflictInfo
    {
        public bool HasConflict { get; set; }
        public string ConflictingAttendee { get; set; } = string.Empty;
        public string ConflictingEventTitle { get; set; } = string.Empty;
        public DateTime ConflictingEventStart { get; set; }
        public DateTime ConflictingEventEnd { get; set; }
    }
}

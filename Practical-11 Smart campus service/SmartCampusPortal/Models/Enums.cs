using System.ComponentModel.DataAnnotations;

namespace SmartCampusPortal.Models;

public enum RequestPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum RequestStatus
{
    Submitted = 1,
    Assigned = 2,
    InProgress = 3,
    Resolved = 4,
    Closed = 5,
    Rejected = 6
}

public enum RequesterRole
{
    Student = 1,
    Faculty = 2,
    Staff = 3,
    Visitor = 4
}

public enum BookingStatus
{
    PendingApproval = 1,
    Confirmed = 2,
    Cancelled = 3,
    Completed = 4
}

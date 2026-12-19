using System.ComponentModel.DataAnnotations;

namespace BarberApi.Dtos.WorksHours;

public record CreateWorksHourRequest(
    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BranchId,

    [param: Required]
    [param: StringLength(20, MinimumLength = 3)]
    string DayOfWeek,

    [param: Required]
    TimeSpan StartTime,

    [param: Required]
    TimeSpan EndTime,

    TimeSpan? BreakStartTime,

    TimeSpan? BreakEndTime);

public record UpdateWorksHourRequest(
    [param: Required]
    [param: Range(1, int.MaxValue)]
    int BranchId,

    [param: Required]
    [param: StringLength(20, MinimumLength = 3)]
    string DayOfWeek,

    [param: Required]
    TimeSpan StartTime,

    [param: Required]
    TimeSpan EndTime,

    TimeSpan? BreakStartTime,

    TimeSpan? BreakEndTime);

public record WorksHourResponse(
    int Id,
    int BranchId,
    string BranchAddress,
    string BranchCity,
    string DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime,
    TimeSpan? BreakStartTime,
    TimeSpan? BreakEndTime);

public record PagedWorksHourResponse(
    IReadOnlyCollection<WorksHourResponse> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);

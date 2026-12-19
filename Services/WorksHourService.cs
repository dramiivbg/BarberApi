using BarberApi.Dtos.WorksHours;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;

namespace BarberApi.Services;

public sealed class WorksHourService(IWorksHourRepository repository)
    : IWorksHourService
{
    private const int MaxPageSize = 100;

    private static readonly Dictionary<string, string> Days =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["lunes"] = "lunes",
            ["monday"] = "lunes",
            ["martes"] = "martes",
            ["tuesday"] = "martes",
            ["miercoles"] = "miércoles",
            ["miércoles"] = "miércoles",
            ["wednesday"] = "miércoles",
            ["jueves"] = "jueves",
            ["thursday"] = "jueves",
            ["viernes"] = "viernes",
            ["friday"] = "viernes",
            ["sabado"] = "sábado",
            ["sábado"] = "sábado",
            ["saturday"] = "sábado",
            ["domingo"] = "domingo",
            ["sunday"] = "domingo"
        };

    public async Task<WorksHourResponse> CreateAsync(
        CreateWorksHourRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureBranchExistsAsync(request.BranchId, cancellationToken);
        var day = NormalizeDay(request.DayOfWeek);
        ValidateTimes(
            request.StartTime,
            request.EndTime,
            request.BreakStartTime,
            request.BreakEndTime);

        if (await repository.DayExistsAsync(
            request.BranchId,
            day,
            null,
            cancellationToken))
        {
            throw new ConflictException(
                "Ya existe un horario para ese día en la sucursal.");
        }

        var worksHour = new WorksHour
        {
            BranchId = request.BranchId,
            DayOfWeek = day,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            BreakStartTime = request.BreakStartTime,
            BreakEndTime = request.BreakEndTime
        };

        await repository.AddAsync(worksHour, cancellationToken);
        var created = await repository.GetByIdAsync(worksHour.Id, cancellationToken);
        return Map(created!);
    }

    public async Task<PagedWorksHourResponse> ListAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await EnsureBranchExistsAsync(branchId, cancellationToken);
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await repository.GetPagedAsync(
            branchId,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedWorksHourResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<WorksHourResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var worksHour = await repository.GetByIdAsync(id, cancellationToken);
        if (worksHour is null)
        {
            throw new NotFoundException("Horario no encontrado.");
        }

        return Map(worksHour);
    }

    public async Task<WorksHourResponse> UpdateAsync(
        int id,
        UpdateWorksHourRequest request,
        CancellationToken cancellationToken)
    {
        var worksHour = await repository.GetByIdAsync(id, cancellationToken);
        if (worksHour is null)
        {
            throw new NotFoundException("Horario no encontrado.");
        }

        await EnsureBranchExistsAsync(request.BranchId, cancellationToken);
        var day = NormalizeDay(request.DayOfWeek);
        ValidateTimes(
            request.StartTime,
            request.EndTime,
            request.BreakStartTime,
            request.BreakEndTime);

        if (await repository.DayExistsAsync(
            request.BranchId,
            day,
            id,
            cancellationToken))
        {
            throw new ConflictException(
                "Ya existe un horario para ese día en la sucursal.");
        }

        worksHour.BranchId = request.BranchId;
        worksHour.DayOfWeek = day;
        worksHour.StartTime = request.StartTime;
        worksHour.EndTime = request.EndTime;
        worksHour.BreakStartTime = request.BreakStartTime;
        worksHour.BreakEndTime = request.BreakEndTime;

        await repository.UpdateAsync(worksHour, cancellationToken);
        var updated = await repository.GetByIdAsync(id, cancellationToken);
        return Map(updated!);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var worksHour = await repository.GetByIdAsync(id, cancellationToken);
        if (worksHour is null)
        {
            throw new NotFoundException("Horario no encontrado.");
        }

        await repository.DeleteAsync(worksHour, cancellationToken);
    }

    private async Task EnsureBranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken)
    {
        if (!await repository.BranchExistsAsync(branchId, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada.");
        }
    }

    private static string NormalizeDay(string dayOfWeek)
    {
        var normalized = dayOfWeek.Trim();
        if (!Days.TryGetValue(normalized, out var day))
        {
            throw new BadRequestException(
                "El día debe ser uno de los siete días de la semana.");
        }

        return day;
    }

    private static void ValidateTimes(
        TimeSpan startTime,
        TimeSpan endTime,
        TimeSpan? breakStartTime,
        TimeSpan? breakEndTime)
    {
        if (startTime < TimeSpan.Zero
            || endTime > TimeSpan.FromHours(24)
            || startTime >= endTime)
        {
            throw new BadRequestException(
                "La hora de inicio debe ser anterior a la hora de fin.");
        }

        if ((breakStartTime.HasValue) != (breakEndTime.HasValue))
        {
            throw new BadRequestException(
                "El descanso debe incluir hora de inicio y hora de fin.");
        }
        if (!breakStartTime.HasValue || !breakEndTime.HasValue)
        {
            return;
        }

        var breakStart = breakStartTime.Value;
        var breakEnd = breakEndTime.Value;

        if (breakStart < startTime
            || breakEnd > endTime
            || breakStart >= breakEnd)
        {
            throw new BadRequestException(
                "El descanso debe estar dentro del horario y tener una duración válida.");
        }
    }

    private static WorksHourResponse Map(WorksHour worksHour)
    {
        return new WorksHourResponse(
            worksHour.Id,
            worksHour.BranchId,
            worksHour.Branch.Address,
            worksHour.Branch.City,
            worksHour.DayOfWeek,
            worksHour.StartTime,
            worksHour.EndTime,
            worksHour.BreakStartTime,
            worksHour.BreakEndTime);
    }
}

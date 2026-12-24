using BarberApi.Dtos.Reservations;
using BarberApi.Exceptions;
using BarberApi.Models;
using BarberApi.Repositories;
using System.Net;

namespace BarberApi.Services;

public sealed class ReservationService(
    IReservationRepository repository,
    IEmailService emailService)
    : IReservationService
{
    private const int MaxPageSize = 100;

    public async Task<ReservationResponse> CreateAsync(
        string userId,
        CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateReferencesAsync(request.BranchId, request.CutId, request.BarberId, cancellationToken);
        await ValidateWorksHourAsync(
            request.BranchId,
            request.ReservationDate,
            cancellationToken);
        await ValidateNoConflictAsync(
            request.BarberId,
            request.ReservationDate,
            null,
            cancellationToken);

        var reservation = new Reservation
        {
            BarberId = request.BarberId,
            CutId = request.CutId,
            BranchId = request.BranchId,
            UserId = userId,
            ReservationDate = request.ReservationDate,
            IsConfirmed = true,
            IsCompleted = false,
            IsCancelled = false
        };

        await repository.AddAsync(reservation, cancellationToken);
        var created = await repository.GetByIdAsync(reservation.Id, cancellationToken);
        await SendReservationConfirmationAsync(created!, cancellationToken);
        return Map(created!);
    }

    private async Task SendReservationConfirmationAsync(
        Reservation reservation,
        CancellationToken cancellationToken)
    {
        var cutName = WebUtility.HtmlEncode(reservation.Cut.Name);
        var cutDescription = WebUtility.HtmlEncode(reservation.Cut.Description);
        var branchAddress = WebUtility.HtmlEncode(reservation.Branch.Address);
        var branchCity = WebUtility.HtmlEncode(reservation.Branch.City);
        var reservationDate = reservation.ReservationDate.ToString("dd/MM/yyyy HH:mm");

        var htmlBody =
            "<p>Tu reserva fue creada y confirmada automáticamente.</p>"
            + $"<p><strong>Corte:</strong> {cutName}</p>"
            + $"<p><strong>Descripción:</strong> {cutDescription}</p>"
            + $"<p><strong>Precio:</strong> {reservation.Cut.Price:N2}</p>"
            + $"<p><strong>Sucursal:</strong> {branchAddress}, {branchCity}</p>"
            + $"<p><strong>Fecha y hora:</strong> {reservationDate}</p>";

        foreach (var recipientEmail in GetRecipientEmails(reservation))
        {
            await emailService.SendAsync(
                recipientEmail,
                "Confirmación de tu reserva",
                htmlBody,
                cancellationToken);
        }
    }

    private async Task SendReservationCancellationAsync(
        Reservation reservation,
        CancellationToken cancellationToken)
    {
        var cutName = WebUtility.HtmlEncode(reservation.Cut.Name);
        var cutDescription = WebUtility.HtmlEncode(reservation.Cut.Description);
        var branchAddress = WebUtility.HtmlEncode(reservation.Branch.Address);
        var branchCity = WebUtility.HtmlEncode(reservation.Branch.City);
        var reservationDate = reservation.ReservationDate.ToString("dd/MM/yyyy HH:mm");

        var htmlBody =
            "<p>Tu reserva fue cancelada correctamente.</p>"
            + $"<p><strong>Corte reservado:</strong> {cutName}</p>"
            + $"<p><strong>Descripción:</strong> {cutDescription}</p>"
            + $"<p><strong>Precio:</strong> {reservation.Cut.Price:N2}</p>"
            + $"<p><strong>Sucursal:</strong> {branchAddress}, {branchCity}</p>"
            + $"<p><strong>Fecha y hora cancelada:</strong> {reservationDate}</p>";

        foreach (var recipientEmail in GetRecipientEmails(reservation))
        {
            await emailService.SendAsync(
                recipientEmail,
                "Cancelación de tu reserva",
                htmlBody,
                cancellationToken);
        }
    }

    private static IReadOnlyCollection<string> GetRecipientEmails(Reservation reservation)
    {
        var recipients = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(reservation.User.Email))
        {
            recipients.Add(reservation.User.Email);
        }

        if (!string.IsNullOrWhiteSpace(reservation.Barber.User.Email))
        {
            recipients.Add(reservation.Barber.User.Email);
        }

        return recipients;
    }

    public async Task<PagedReservationResponse> ListAsync(
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        int branchId,
        string? filterUserId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        await ValidateBranchAccessAsync(
            userId,
            isSuperAdmin,
            isAdmin,
            branchId,
            cancellationToken);

        string? reservationUserId;
        string? assignedAdminId = null;

        if (isSuperAdmin)
        {
            reservationUserId = filterUserId;
        }
        else if (isAdmin)
        {
            reservationUserId = filterUserId;
            assignedAdminId = userId;
        }
        else
        {
            reservationUserId = userId;
        }

        var (items, totalCount) = await repository.GetPagedAsync(
            branchId,
            reservationUserId,
            assignedAdminId,
            pageNumber,
            pageSize,
            cancellationToken);

        return new PagedReservationResponse(
            items.Select(Map).ToArray(),
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<ReservationResponse> GetByIdAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(id, cancellationToken);
        EnsureFound(reservation);

        if (!isSuperAdmin && !isAdmin)
        {
            EnsureOwned(reservation!, userId);
        }
        else
        {
            await ValidateAdminBranchAccessAsync(
                userId,
                isSuperAdmin,
                reservation!.BranchId,
                cancellationToken);
        }
        return Map(reservation!);
    }

    public async Task<ReservationResponse> UpdateAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        UpdateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(id, cancellationToken);
        EnsureFound(reservation);

        if (!isSuperAdmin && !isAdmin)
        {
            EnsureOwned(reservation!, userId);
        }
        else
        {
            await ValidateAdminBranchAccessAsync(
                userId,
                isSuperAdmin,
                reservation!.BranchId,
                cancellationToken);
            await ValidateAdminBranchAccessAsync(
                userId,
                isSuperAdmin,
                request.BranchId,
                cancellationToken);
        }

        if (reservation!.IsCancelled)
        {
            throw new ConflictException("No se puede actualizar una reserva cancelada.");
        }
        if (reservation.IsCompleted)
        {
            throw new ConflictException("No se puede actualizar una reserva completada.");
        }

        await ValidateReferencesAsync(request.BranchId, request.CutId, request.BarberId, cancellationToken);
        await ValidateWorksHourAsync(
            request.BranchId,
            request.ReservationDate,
            cancellationToken);
        await ValidateNoConflictAsync(
            request.BarberId,
            request.ReservationDate,
            id,
            cancellationToken);

        reservation.BarberId = request.BarberId;
        reservation.CutId = request.CutId;
        reservation.BranchId = request.BranchId;
        reservation.ReservationDate = request.ReservationDate;

        await repository.UpdateAsync(reservation, cancellationToken);
        var updated = await repository.GetByIdAsync(id, cancellationToken);
        return Map(updated!);
    }

    public async Task CancelAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(id, cancellationToken);
        EnsureFound(reservation);

        if (!isSuperAdmin && !isAdmin)
        {
            EnsureOwned(reservation!, userId);
        }
        else
        {
            await ValidateAdminBranchAccessAsync(
                userId,
                isSuperAdmin,
                reservation!.BranchId,
                cancellationToken);
        }

        if (reservation!.IsCompleted)
        {
            throw new ConflictException("No se puede cancelar una reserva completada.");
        }
        if (reservation.IsCancelled)
        {
            return;
        }

        reservation.IsCancelled = true;
        await repository.UpdateAsync(reservation, cancellationToken);
        await SendReservationCancellationAsync(reservation, cancellationToken);
    }

    public async Task<ReservationResponse> ConfirmAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(id, cancellationToken);
        EnsureFound(reservation);
        await ValidateAdminBranchAccessAsync(
            userId,
            isSuperAdmin,
            reservation!.BranchId,
            cancellationToken);

        if (reservation!.IsCancelled)
        {
            throw new ConflictException("No se puede confirmar una reserva cancelada.");
        }
        if (reservation.IsCompleted)
        {
            throw new ConflictException("No se puede confirmar una reserva completada.");
        }

        reservation.IsConfirmed = true;
        await repository.UpdateAsync(reservation, cancellationToken);
        return Map(reservation);
    }

    public async Task<ReservationResponse> CompleteAsync(
        int id,
        string userId,
        bool isSuperAdmin,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(id, cancellationToken);
        EnsureFound(reservation);
        await ValidateAdminBranchAccessAsync(
            userId,
            isSuperAdmin,
            reservation!.BranchId,
            cancellationToken);

        if (reservation!.IsCancelled)
        {
            throw new ConflictException("No se puede completar una reserva cancelada.");
        }
        if (!reservation.IsConfirmed)
        {
            throw new ConflictException("La reserva debe estar confirmada antes de completarse.");
        }

        reservation.IsCompleted = true;
        await repository.UpdateAsync(reservation, cancellationToken);
        return Map(reservation);
    }

    private async Task ValidateReferencesAsync(
        int branchId,
        int cutId,
        int barberId,
        CancellationToken cancellationToken)
    {
        if (!await repository.BranchExistsAndIsActiveAsync(branchId, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada o inactiva.");
        }
        if (!await repository.CutBelongsToBranchAsync(cutId, branchId, cancellationToken))
        {
            throw new NotFoundException("El corte no pertenece a la sucursal indicada.");
        }
        if (!await repository.BarberBelongsToBranchAsync(barberId, branchId, cancellationToken))
        {
            throw new NotFoundException("El barbero no pertenece a la sucursal indicada.");
        }
    }

    private async Task ValidateNoConflictAsync(
        int barberId,
        DateTime reservationDate,
        int? excludedReservationId,
        CancellationToken cancellationToken)
    {
        if (await repository.HasConflictAsync(
            barberId,
            reservationDate,
            excludedReservationId,
            cancellationToken))
        {
            throw new ConflictException("El barbero ya tiene una reserva en esa fecha y hora.");
        }
    }

    private async Task ValidateWorksHourAsync(
        int branchId,
        DateTime reservationDate,
        CancellationToken cancellationToken)
    {
        var dayOfWeek = reservationDate.DayOfWeek switch
        {
            DayOfWeek.Monday => "lunes",
            DayOfWeek.Tuesday => "martes",
            DayOfWeek.Wednesday => "miércoles",
            DayOfWeek.Thursday => "jueves",
            DayOfWeek.Friday => "viernes",
            DayOfWeek.Saturday => "sábado",
            DayOfWeek.Sunday => "domingo",
            _ => throw new BadRequestException("Día de reserva no válido.")
        };

        var worksHour = await repository.GetWorksHourAsync(
            branchId,
            dayOfWeek,
            cancellationToken);

        if (worksHour is null)
        {
            throw new ConflictException(
                "La sucursal no atiende ese día.");
        }

        var reservationTime = reservationDate.TimeOfDay;
        if (reservationTime < worksHour.StartTime
            || reservationTime >= worksHour.EndTime)
        {
            throw new ConflictException(
                "La hora seleccionada está fuera del horario de atención.");
        }

        if (worksHour.BreakStartTime.HasValue
            && worksHour.BreakEndTime.HasValue
            && reservationTime >= worksHour.BreakStartTime.Value
            && reservationTime < worksHour.BreakEndTime.Value)
        {
            throw new ConflictException(
                "La hora seleccionada corresponde al descanso de la sucursal.");
        }
    }

    private static void EnsureFound(Reservation? reservation)
    {
        if (reservation is null)
        {
            throw new NotFoundException("Reserva no encontrada.");
        }
    }

    private static void EnsureOwned(Reservation reservation, string userId)
    {
        if (!string.Equals(reservation.UserId, userId, StringComparison.Ordinal))
        {
            throw new ForbiddenException("No puedes acceder a una reserva de otro usuario.");
        }
    }

    private static void EnsureBranch(Reservation reservation, int branchId)
    {
        if (reservation.BranchId != branchId)
        {
            throw new NotFoundException("Reserva no encontrada en esta sucursal.");
        }
    }

    private async Task ValidateBranchAccessAsync(
        string userId,
        bool isSuperAdmin,
        bool isAdmin,
        int branchId,
        CancellationToken cancellationToken)
    {
        if (!await repository.BranchExistsAndIsActiveAsync(branchId, cancellationToken))
        {
            throw new NotFoundException("Sucursal no encontrada o inactiva.");
        }

        if (isSuperAdmin)
        {
            return;
        }
        if (isAdmin)
        {
            await ValidateAdminBranchAccessAsync(
                userId,
                false,
                branchId,
                cancellationToken);
        }
    }

    private async Task ValidateAdminBranchAccessAsync(
        string userId,
        bool isSuperAdmin,
        int branchId,
        CancellationToken cancellationToken)
    {
        if (isSuperAdmin)
        {
            return;
        }

        if (!await repository.UserIsAssignedToBranchAsync(
            userId,
            branchId,
            cancellationToken))
        {
            throw new ForbiddenException(
                "No tienes acceso administrativo a esta sucursal.");
        }
    }

    private static ReservationResponse Map(Reservation reservation)
    {
        return new ReservationResponse(
            reservation.Id,
            reservation.BarberId,
            reservation.CutId,
            reservation.Cut.Name,
            reservation.BranchId,
            reservation.Branch.Address,
            reservation.Branch.City,
            reservation.UserId,
            reservation.IsConfirmed,
            reservation.IsCompleted,
            reservation.IsCancelled,
            reservation.ReservationDate);
    }
}

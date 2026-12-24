using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class ReservationRepository(AppDbContext dbContext)
    : IReservationRepository
{
    public async Task<Reservation?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Reservations
            .AsNoTracking()
            .Include(reservation => reservation.Barber)
                .ThenInclude(barber => barber.User)
            .Include(reservation => reservation.Cut)
            .Include(reservation => reservation.Branch)
            .Include(reservation => reservation.User)
            .FirstOrDefaultAsync(reservation => reservation.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Reservation> Items, int TotalCount)> GetPagedAsync(
        int branchId,
        string? userId,
        string? assignedAdminId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Reservations
            .AsNoTracking()
            .Include(reservation => reservation.Barber)
            .Include(reservation => reservation.Cut)
            .Include(reservation => reservation.Branch)
            .Include(reservation => reservation.User)
            .AsQueryable();

        query = query.Where(reservation => reservation.BranchId == branchId);

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(reservation => reservation.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(assignedAdminId))
        {
            query = query.Where(reservation =>
                dbContext.Governments.Any(government =>
                    government.AdminId == assignedAdminId
                    && government.BranchId == reservation.BranchId));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(reservation => reservation.ReservationDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> UserIsAssignedToBranchAsync(
        string userId,
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Governments
            .AsNoTracking()
            .AnyAsync(government =>
                government.AdminId == userId
                && government.BranchId == branchId,
                cancellationToken);
    }

    public async Task<bool> BranchExistsAndIsActiveAsync(
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .AsNoTracking()
            .AnyAsync(branch => branch.Id == branchId && branch.IsActive, cancellationToken);
    }

    public async Task<bool> CutBelongsToBranchAsync(
        int cutId,
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Cuts
            .AsNoTracking()
            .AnyAsync(cut => cut.Id == cutId && cut.BranchId == branchId, cancellationToken);
    }

    public async Task<bool> BarberBelongsToBranchAsync(
        int barberId,
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Barbers
            .AsNoTracking()
            .AnyAsync(barber => barber.Id == barberId && barber.BranchId == branchId, cancellationToken);
    }

    public async Task<WorksHour?> GetWorksHourAsync(
        int branchId,
        string dayOfWeek,
        CancellationToken cancellationToken)
    {
        return await dbContext.WorksHours
            .AsNoTracking()
            .FirstOrDefaultAsync(
            worksHour =>
                worksHour.BranchId == branchId
                && worksHour.DayOfWeek.ToLower() == dayOfWeek.ToLower(),
            cancellationToken);
    }

    public async Task<bool> HasConflictAsync(
        int barberId,
        DateTime reservationDate,
        int? excludedReservationId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Reservations
            .AsNoTracking()
            .AnyAsync(reservation =>
                reservation.BarberId == barberId
                && reservation.ReservationDate == reservationDate
                && !reservation.IsCancelled
                && (!excludedReservationId.HasValue || reservation.Id != excludedReservationId.Value),
                cancellationToken);
    }

    public async Task AddAsync(
        Reservation reservation,
        CancellationToken cancellationToken)
    {
        dbContext.Reservations.Add(reservation);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Reservation reservation,
        CancellationToken cancellationToken)
    {
        dbContext.Reservations.Update(reservation);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class BarberRepository(AppDbContext dbContext)
    : IBarberRepository
{
    public async Task<Barber?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Barbers
            .Include(barber => barber.User)
            .Include(barber => barber.Branch)
            .FirstOrDefaultAsync(barber => barber.Id == id, cancellationToken);
    }

    public async Task<bool> UserExistsAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .AsNoTracking()
            .AnyAsync(user => user.Id == userId, cancellationToken);
    }

    public async Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .AsNoTracking()
            .AnyAsync(branch => branch.Id == branchId, cancellationToken);
    }

    public async Task<bool> AssignmentExistsAsync(
        string userId,
        int branchId,
        int? excludedBarberId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Barbers
            .AsNoTracking()
            .AnyAsync(barber =>
                barber.userId == userId
                && barber.BranchId == branchId
                && (!excludedBarberId.HasValue || barber.Id != excludedBarberId.Value),
                cancellationToken);
    }

    public async Task<bool> HasReservationsAsync(
        int barberId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Reservations
            .AsNoTracking()
            .AnyAsync(reservation => reservation.BarberId == barberId, cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Barber> Items, int TotalCount)> GetPagedAsync(
        int? branchId,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Barbers
            .AsNoTracking()
            .Include(barber => barber.User)
            .Include(barber => barber.Branch)
            .AsQueryable();

        if (branchId.HasValue)
        {
            query = query.Where(barber => barber.BranchId == branchId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(barber =>
                (barber.User.Email != null && barber.User.Email.Contains(term))
                || (barber.User.UserName != null && barber.User.UserName.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(barber => barber.User.Email)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        Barber barber,
        CancellationToken cancellationToken)
    {
        dbContext.Barbers.Add(barber);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Barber barber,
        CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Barber barber,
        CancellationToken cancellationToken)
    {
        dbContext.Barbers.Remove(barber);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

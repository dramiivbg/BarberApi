using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class WorksHourRepository(AppDbContext dbContext)
    : IWorksHourRepository
{
    public async Task<WorksHour?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.WorksHours
            .AsNoTracking()
            .Include(worksHour => worksHour.Branch)
            .FirstOrDefaultAsync(worksHour => worksHour.Id == id, cancellationToken);
    }

    public async Task<bool> BranchExistsAsync(
        int branchId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .AsNoTracking()
            .AnyAsync(branch => branch.Id == branchId, cancellationToken);
    }

    public async Task<bool> DayExistsAsync(
        int branchId,
        string dayOfWeek,
        int? excludedWorksHourId,
        CancellationToken cancellationToken)
    {
        return await dbContext.WorksHours
            .AsNoTracking()
            .AnyAsync(worksHour =>
                worksHour.BranchId == branchId
                && worksHour.DayOfWeek.ToLower() == dayOfWeek.ToLower()
                && (!excludedWorksHourId.HasValue || worksHour.Id != excludedWorksHourId.Value),
                cancellationToken);
    }

    public async Task<(IReadOnlyCollection<WorksHour> Items, int TotalCount)> GetPagedAsync(
        int branchId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.WorksHours
            .AsNoTracking()
            .Include(worksHour => worksHour.Branch)
            .Where(worksHour => worksHour.BranchId == branchId);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(worksHour => worksHour.StartTime)
            .ThenBy(worksHour => worksHour.DayOfWeek)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        WorksHour worksHour,
        CancellationToken cancellationToken)
    {
        dbContext.WorksHours.Add(worksHour);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        WorksHour worksHour,
        CancellationToken cancellationToken)
    {
        dbContext.WorksHours.Update(worksHour);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        WorksHour worksHour,
        CancellationToken cancellationToken)
    {
        dbContext.WorksHours.Remove(worksHour);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

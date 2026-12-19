using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Repositories;

public sealed class PlanRepository(AppDbContext dbContext)
    : IPlanRepository
{
    public async Task<Plan?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await dbContext.Plans
            .AsNoTracking()
            .FirstOrDefaultAsync(plan => plan.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Plan> Items, int TotalCount)> GetPagedAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Plans
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(plan =>
                plan.Name.Contains(term)
                || plan.Description.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(plan => plan.Price)
            .ThenBy(plan => plan.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}

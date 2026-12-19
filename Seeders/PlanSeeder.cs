using BarberApi.Data;
using BarberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Seeders;

public static class PlanSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var plans = new[]
        {
            new Plan
            {
                Name = "basico",
                Description = "Plan basico",
                Price = 80000m
            },
            new Plan
            {
                Name = "premium",
                Description = "Plan premium",
                Price = 150000m
            }
        };

        foreach (var seedPlan in plans)
        {
            var existingPlan = await dbContext.Plans
                .FirstOrDefaultAsync(plan =>
                    plan.Name.ToLower() == seedPlan.Name,
                    CancellationToken.None);

            if (existingPlan is null)
            {
                dbContext.Plans.Add(seedPlan);
                continue;
            }

            existingPlan.Description = seedPlan.Description;
            existingPlan.Price = seedPlan.Price;
        }

        await dbContext.SaveChangesAsync(CancellationToken.None);
    }
}

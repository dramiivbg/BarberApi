using BarberApi.Data;

namespace BarberApi.Services;

public sealed class CutImageService(AppDbContext db, IWebHostEnvironment env)
{
    public async Task<string?> SaveAsync(
        int id, byte[] bytes, string ext, CancellationToken ct)
    {
        var cut = await db.Cuts.FindAsync([id], ct);
        if (cut is null) return null;

        var folder = Path.Combine(env.ContentRootPath, "uploads");
        Directory.CreateDirectory(folder);

        var previous = cut.ImageUrl;
        var name = $"{Guid.NewGuid()}.{ext}";
        await File.WriteAllBytesAsync(Path.Combine(folder, name), bytes, ct);

        cut.ImageUrl = $"/imagenes/{name}";
        await db.SaveChangesAsync(ct);

        if (previous?.StartsWith("/imagenes/") == true)
            File.Delete(Path.Combine(folder, Path.GetFileName(previous)));

        return cut.ImageUrl;
    }
}
using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

/// <summary>
/// One pass at startup: asks Open Food Facts for the additives of barcode foods cached
/// before Fuel kept them, so diary entries logged earlier get their E mark too. Paced
/// under OFF's 100 product reads/min; a food OFF can't resolve stays unchecked and is
/// retried on the next start.
/// </summary>
public class AdditivesBackfillService(
    IServiceScopeFactory scopes,
    IBarcodeFoodLookup lookup,
    ILogger<AdditivesBackfillService> logger,
    TimeSpan? pace = null) : BackgroundService
{
    private readonly TimeSpan _pace = pace ?? TimeSpan.FromSeconds(1);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        if (!lookup.Enabled) return;
        try
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var pending = await db.Foods
                .Where(f => f.Barcode != null && f.AdditivesCheckedAtUtc == null)
                .ToListAsync(ct);
            foreach (var food in pending)
            {
                var match = await lookup.LookupAsync(food.Barcode!, ct);
                // honey: an unresolved food is asked again every start; stamp misses too
                // if many legacy barcodes ever drop out of OFF.
                if (match is not null)
                {
                    food.Additives = match.Additives?.ToList();
                    food.AdditivesCheckedAtUtc = DateTime.UtcNow;
                    await db.SaveChangesAsync(ct);
                }
                await Task.Delay(_pace, ct);
            }
            if (pending.Count > 0)
                logger.LogInformation("Additives backfill checked {Count} barcode foods", pending.Count);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Shutting down: the rest waits for the next start.
        }
        catch (Exception ex)
        {
            // Never take the host down over this; unchecked foods retry on the next start.
            logger.LogWarning(ex, "Additives backfill stopped");
        }
    }
}

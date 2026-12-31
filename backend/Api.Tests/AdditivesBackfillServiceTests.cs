using Api.Data;
using Api.Models;
using Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Api.Tests;

/// <summary>The startup pass that fills additives for barcode foods cached before Fuel kept them.</summary>
public class AdditivesBackfillServiceTests
{
    [Fact]
    public async Task Backfill_FillsUncheckedBarcodeFoods_AndLeavesUnresolvedForNextStart()
    {
        var dbName = $"backfill_{Guid.NewGuid()}"; // outside the lambda: one DB for every scope
        var services = new ServiceCollection()
            .AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(dbName))
            .BuildServiceProvider();
        var checkedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        using (var scope = services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Foods.AddRange(
                MakeFood("legacy", "111"),
                MakeFood("gone from OFF", "222"),
                MakeFood("already checked", "333", checkedAt),
                MakeFood("hand-entered", null));
            await db.SaveChangesAsync();
        }
        var asked = new List<string>();
        var lookup = new StubLookup(code =>
        {
            asked.Add(code);
            return code == "111" ? new BarcodeMatch("x", 1, null, null, null, "Test", ["E250"]) : null;
        });

        var service = new AdditivesBackfillService(
            services.GetRequiredService<IServiceScopeFactory>(), lookup,
            NullLogger<AdditivesBackfillService>.Instance, TimeSpan.Zero);
        await service.StartAsync(CancellationToken.None);
        await service.ExecuteTask!;

        Assert.Equal(new[] { "111", "222" }, asked.Order());
        using var verify = services.CreateScope();
        var foods = verify.ServiceProvider.GetRequiredService<AppDbContext>().Foods.ToDictionary(f => f.Name);
        Assert.Equal(new[] { "E250" }, foods["legacy"].Additives);
        Assert.NotNull(foods["legacy"].AdditivesCheckedAtUtc);
        Assert.Null(foods["gone from OFF"].AdditivesCheckedAtUtc);
        Assert.Equal(checkedAt, foods["already checked"].AdditivesCheckedAtUtc);
    }

    private static Food MakeFood(string name, string? barcode, DateTime? checkedAt = null) => new()
    {
        Name = name, NormalizedName = name, DefaultUoM = "g", CaloriesPerUnit = 1,
        Barcode = barcode, AdditivesCheckedAtUtc = checkedAt,
    };

    private class StubLookup(Func<string, BarcodeMatch?> answer) : IBarcodeFoodLookup
    {
        public bool Enabled => true;
        public Task<BarcodeMatch?> LookupAsync(string barcode, CancellationToken ct) =>
            Task.FromResult(answer(barcode));
    }
}

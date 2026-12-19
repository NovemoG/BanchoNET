using BanchoNET.Core.Abstractions.Repositories;
using BanchoNET.Core.Abstractions.Services;

namespace BanchoNET.Services;

public sealed class PendingBeatmapRanker(
    ILogger logger,
    IServiceScopeFactory scopeFactory
) : IPendingBeatmapRanker
{
    private int _running;

    public bool TryStart() {
        if (Interlocked.Exchange(ref _running, 1) == 1) return false;

        _ = Task.Run(Rank);
        return true;
    }

    private async Task Rank() {
        try
        {
            logger.LogInfo("Ranking pending beatmaps...", caller: nameof(PendingBeatmapRanker));

            await using var scope = scopeFactory.CreateAsyncScope();
            var beatmaps = scope.ServiceProvider.GetRequiredService<IBeatmapsRepository>();

            var setIds = await beatmaps.RankAllPending();

            logger.LogInfo($"Ranked pending beatmaps in {setIds.Count} beatmapsets", caller: nameof(PendingBeatmapRanker));
        }
        catch (Exception ex)
        {
            logger.LogError("Ranking pending beatmaps stopped", ex, caller: nameof(PendingBeatmapRanker));
        }
        finally
        {
            Interlocked.Exchange(ref _running, 0);
        }
    }
}
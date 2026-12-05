using BanchoNET.Core.Models;
using BanchoNET.Core.Models.Dtos;
using BanchoNET.Core.Models.Scores;

namespace BanchoNET.Core.Abstractions.Repositories;

public interface IScoresRepository
{
    Task<ScoreLeaderboard> GetLeaderboardScores(
        int mapId,
        GameMode mode,
        LeaderboardType type,
        string mods,
        int playerId,
        string country,
        HashSet<int> friends,
        HashSet<int> teammates,
        bool representedByPp,
        LeaderboardSort sort,
        int limit
    );

    Task<ScoreLeaderboardPreferences> GetLeaderboardPreferences(int playerId);
    Task<ScoreDto?> GetPlayerRecentScore(int playerId);
    Task<ScoreDto?> GetPlayerBestScoreOnMap(int playerId, GameMode mode, int mapId, bool performancePoints, string? mods = null);
    Task<int> GetLeaderboardPosition(ScoreDto score, bool performancePoints, LeaderboardSort sort, string? mods = null);

    Task<ScoreDto?> GetScore(long id);
    Task<bool> GetLeaderboardPerformancePoints(int playerId);
    Task<List<long>> PurgeOldScores();
    
    Task ToggleBeatmapScoresVisibility(int mapId);
    Task ToggleBeatmapScoresVisibility(string md5);
    
    Task RefreshScoresRankedStatus(IReadOnlyCollection<int> mapIds);
    Task RecalculatePlayerStats(IEnumerable<(int PlayerId, GameMode Mode)> players);

    Task<List<ScoreDto>> GetPlayerRecentScores(
        int playerId,
        GameMode mode,
        int start = 0,
        int count = 50,
        bool failed = false,
        ScoreFilter? filter = null
    );

    Task<int> PlayerRecentScoresCount(
        int playerId,
        GameMode mode,
        bool failed = false,
        ScoreFilter? filter = null
    );

    Task<List<ScoreDto>> GetPlayerFirstPlaceScores(
        int playerId,
        GameMode mode,
        int start = 0,
        int count = 50,
        ScoreFilter? filter = null
    );

    Task<int> PlayerFirstPlaceScoresCount(
        int playerId,
        GameMode mode,
        ScoreFilter? filter = null
    );

    Task<ScoreDto?> GetBestBeatmapScore(
        string md5,
        GameMode mode
    );
    
    Task<ScoreDto?> GetBestBeatmapScore(
        int mapId,
        GameMode mode
    );
    
    Task<List<ScoreDto>> GetPlayerBestScores(
        int playerId,
        GameMode mode,
        int offset,
        int limit
    );
    
    Task<List<ScoreDto>> GetPlayerFilteredBestScores(
        int playerId,
        GameMode mode,
        int offset,
        int limit,
        ScoreFilter filter
    );

    /// <summary>
    /// How many scores <see cref="GetPlayerFilteredBestScores"/> can page through.
    /// </summary>
    Task<int> GetPlayerFilteredBestScoresCount(
        int playerId,
        GameMode mode,
        ScoreFilter filter
    );

    Task<List<ScoreDto>> GetBestScores(
        GameMode mode,
        int skip = 0,
        int count = 50
    );

    /// <summary>
    /// How many scores <see cref="GetBestScores"/> can page through.
    /// </summary>
    Task<int> GetBestScoresCount(
        GameMode mode
    );

    Task<List<ScoreDto>> GetRecentScores(
        GameMode mode,
        int skip = 0,
        int count = 50
    );
}
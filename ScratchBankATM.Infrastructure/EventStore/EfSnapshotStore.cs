using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Infrastructure.EventStore.Entities;
using ScratchBankATM.Infrastructure.EventStore.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ScratchBankATM.Infrastructure.EventStore;

public class EfSnapshotStore : ISnapshotStore
{
    private readonly EventStoreDbContext _dbContext;
    private readonly ILogger<EfSnapshotStore> _logger;
    private readonly SnapshotConfiguration _snapshotConfig;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public EfSnapshotStore(
        EventStoreDbContext dbContext,
        ILogger<EfSnapshotStore> logger,
        IOptions<SnapshotConfiguration> snapshotConfig)
    {
        _dbContext = dbContext;
        _logger = logger;
        _snapshotConfig = snapshotConfig.Value;
    }

    public async Task<(T? snapshot, int version)?> GetLatestSnapshotAsync<T>(Guid aggregateId) where T : class
    {
        var aggregateType = GetAggregateTypeFromSnapshotType<T>();

        var snapshotEntity = await _dbContext.Snapshots
            .Where(s => s.AggregateType == aggregateType && s.AggregateId == aggregateId)
            .OrderByDescending(s => s.Version)
            .FirstOrDefaultAsync();

        if (snapshotEntity is null)
        {
            return null;
        }

        try
        {
            var snapshot = JsonSerializer.Deserialize<T>(snapshotEntity.SnapshotData, _jsonOptions);

            return (snapshot, snapshotEntity.Version);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize snapshot for {AggregateType} aggregate {AggregateId}",
                aggregateType, aggregateId);

            throw new InvalidOperationException(
                $"Failed to deserialize snapshot for {aggregateType} aggregate {aggregateId}", ex);
        }
    }

    public async Task SaveSnapshotAsync<T>(Guid aggregateId, T snapshot, int version) where T : class
    {
        var aggregateType = GetAggregateTypeFromSnapshotType<T>();

        var snapshotEntity = SnapshotEntity.Create(
            id: Guid.NewGuid(),
            aggregateId: aggregateId,
            aggregateType: aggregateType,
            version: version,
            snapshotType: typeof(T).Name,
            snapshotData: JsonSerializer.Serialize(snapshot, _jsonOptions),
            createdAtUtc: DateTime.UtcNow);

        await _dbContext.Snapshots.AddAsync(snapshotEntity);
    }

    public async Task CleanupOldSnapshotsAsync(Guid aggregateId)
    {
        var snapshots = await _dbContext.Snapshots
            .Where(s => s.AggregateId == aggregateId)
            .GroupBy(s => s.AggregateType)
            .ToListAsync();

        foreach (var group in snapshots)
        {
            var aggregateType = group.Key;
            var orderedSnapshots = group.OrderByDescending(s => s.Version).ToList();

            if (orderedSnapshots.Count > _snapshotConfig.MaxSnapshotsToKeep)
            {
                var snapshotsToRemove = orderedSnapshots
                    .Skip(_snapshotConfig.MaxSnapshotsToKeep)
                    .ToList();

                _dbContext.Snapshots.RemoveRange(snapshotsToRemove);
            }
        }
    }

    private static string GetAggregateTypeFromSnapshotType<T>()
    {
        var snapshotTypeName = typeof(T).Name;
        if (snapshotTypeName.EndsWith("Snapshot"))
        {
            return snapshotTypeName.Substring(0, snapshotTypeName.Length - "Snapshot".Length);
        }

        return snapshotTypeName;
    }
}
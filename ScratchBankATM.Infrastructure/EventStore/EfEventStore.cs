using ScratchBankATM.Domain;
using ScratchBankATM.Domain.Events;
using ScratchBankATM.Domain.Exceptions;
using ScratchBankATM.Domain.Repository;
using ScratchBankATM.Domain.ValueObjects;
using ScratchBankATM.Infrastructure.EventStore.Entities;
using ScratchBankATM.Infrastructure.EventStore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ScratchBankATM.Infrastructure.EventStore;

public class EfEventStore : IEventStore
{
    private readonly EventStoreDbContext _dbContext;
    private readonly ILogger<EfEventStore> _logger;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public EfEventStore(
        EventStoreDbContext dbContext,
        ILogger<EfEventStore> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IEventStream> GetStreamAsync(StreamId streamId)
    {
        var events = await _dbContext.Events
            .AsNoTracking()
            .ForStream(streamId)
            .OrderBy(e => e.Version)
            .ToListAsync();

        var domainEvents = events.Select(DeserializeEvent);
        var stream = EventStream.Create(streamId, domainEvents);

        return stream;
    }

    public async Task<IEventStream> GetPartialStreamAsync(StreamId streamId, int afterVersion)
    {
        var events = await _dbContext.Events
            .AsNoTracking()
            .Where(e => e.AggregateType == streamId.AggregateType && e.AggregateId == streamId.AggregateId && e.Version > afterVersion)
            .OrderBy(e => e.Version)
            .ToListAsync();

        var domainEvents = events.Select(DeserializeEvent);
        var stream = EventStream.Create(streamId, domainEvents);

        _logger.LogDebug("Loaded partial stream {StreamId} with {EventCount} events after version {AfterVersion}",
            streamId.Value, stream.Events.Count, afterVersion);

        return stream;
    }

    public async Task AppendAsync<T>(StreamId streamId, T aggregate, IReadOnlyCollection<DomainEvent> uncommittedEvents)
        where T : AggregateRoot
    {
        try
        {
            foreach (var uncommittedEvent in uncommittedEvents)
            {
                var eventEntity = EventEntity.Create(
                    id: uncommittedEvent.Id,
                    streamId: streamId,
                    eventType: uncommittedEvent.GetType().Name,
                    version: uncommittedEvent.Version,
                    eventData: JsonSerializer.Serialize(uncommittedEvent, uncommittedEvent.GetType(), _jsonOptions),
                    occurredAtUtc: uncommittedEvent.Timestamp
                );

                await _dbContext.Events.AddAsync(eventEntity);
            }

            await _dbContext.SaveChangesAsync();

            aggregate.ClearUncommittedEvents();
        }
        catch (DbUpdateException ex) when (
            ex.InnerException?.Message?.Contains("duplicate key") is true ||
            ex.InnerException?.Message?.Contains("UNIQUE constraint") is true ||
            ex.InnerException?.Message?.Contains("IX_Events_Stream_Version") is true)
        {
            _logger.LogError(ex, "Concurrency conflict on stream {StreamId}", streamId.Value);

            throw new ConcurrencyException(streamId.AggregateId, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving events to stream {StreamId}: {ErrorMessage}",
                streamId.Value, ex.Message);
            throw;
        }
    }

    private DomainEvent DeserializeEvent(EventEntity eventEntity)
    {
        var eventType = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == eventEntity.EventType);

        if (eventType is null)
        {
            throw new InvalidOperationException($"Event type {eventEntity.EventType} not found");
        }

        var @event = JsonSerializer.Deserialize(eventEntity.EventData, eventType, _jsonOptions) as DomainEvent;
        if (@event is null)
        {
            throw new InvalidOperationException($"Failed to deserialize event {eventEntity.Id}");
        }

        return @event;
    }
}
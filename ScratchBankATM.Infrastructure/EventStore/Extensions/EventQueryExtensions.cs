using ScratchBankATM.Domain;
using ScratchBankATM.Domain.ValueObjects;
using ScratchBankATM.Infrastructure.EventStore.Entities;

namespace ScratchBankATM.Infrastructure.EventStore.Extensions;

internal static class EventQueryExtensions
{
    internal static IQueryable<EventEntity> ForStream(
        this IQueryable<EventEntity> events,
        StreamId streamId)
    {
        return events.Where(e =>
            e.AggregateType == streamId.AggregateType &&
            e.AggregateId == streamId.AggregateId);
    }

    internal static IQueryable<EventEntity> ForAggregate<T>(
        this IQueryable<EventEntity> events,
        Guid aggregateId) where T : AggregateRoot
    {
        var streamId = StreamId.ForAggregate<T>(aggregateId);
        return events.ForStream(streamId);
    }
}
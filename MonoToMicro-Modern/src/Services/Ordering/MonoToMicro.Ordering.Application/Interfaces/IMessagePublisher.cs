using MonoToMicro.Contracts.Events;

namespace MonoToMicro.Ordering.Application.Interfaces;

public interface IMessagePublisher
{
    Task PublishOrderPlacedEventAsync(OrderPlacedEvent orderPlacedEvent);
}

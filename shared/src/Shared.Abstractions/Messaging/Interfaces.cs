namespace Shared.Abstractions.Messaging
{
    public interface IEvent { }
    public interface IEventPublisher
    {
        Task PublishAsync<T>(T @event, CancellationToken ct = default) where T : class;
    }
}

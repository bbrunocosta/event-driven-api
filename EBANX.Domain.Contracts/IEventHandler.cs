namespace EBANX.Domain.Contracts;
public interface IEventHandler
{
	string Name { get; }
	Task<IEventResult> ProcessEventAsync(IEvent eventData);
}
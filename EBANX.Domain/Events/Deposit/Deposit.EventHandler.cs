using EBANX.Domain.Contracts;

namespace EBANX.Domain;
public class DepositEventHandler : IEventHandler
{
	public string Name { get; } = EBANXEventNames.Deposit;
	private readonly IAppDbcontext Dbcontext;
	public DepositEventHandler(IAppDbcontext dbcontext)
	{
		Dbcontext = dbcontext;
	}
	public async Task<IEventResult> ProcessEventAsync(IEvent eventData)
	{
		if (eventData is not DepositEvent e)
			throw new ArgumentException("Invalid event");

		if (e.Type != Name)
			throw new ArgumentException("Invalid event");

		if (string.IsNullOrWhiteSpace(e.Destination))
			throw new ArgumentException("Invalid event");

		if (e.Amount <= 0)
			throw new ArgumentException("Amount should be greater than 0");

		var newBalance = await Dbcontext.PostEvent(e.Destination, e);
		return new DepositEventResult(e.Destination, newBalance);
	}
}


public class TransferEventHandler : IEventHandler
{
	public string Name { get; } = EventNames.Transfer;
	private readonly IAppDbcontext Dbcontext;
	public TransferEventHandler(IAppDbcontext dbcontext)
	{
		Dbcontext = dbcontext;
	}
	public async Task<IEventResult> ProcessEventAsync(IEvent eventData)
	{
		if (eventData is not TransferEvent e)
			throw new ArgumentException("Invalid event");

		if (e.Type != Name)
			throw new ArgumentException("Invalid event");

		if (string.IsNullOrWhiteSpace(e.Origin))
			throw new ArgumentException("Invalid event");

		if (string.IsNullOrWhiteSpace(e.Destination))
			throw new ArgumentException("Invalid event");

		if (e.Amount <= 0)
			throw new ArgumentException("Amount should be greater than 0");

		if (!await Dbcontext.ContainsKey(e.Origin) || !await Dbcontext.ContainsKey(e.Destination))
			return new NotFoundEventResult();

		if (await Dbcontext.GetBalance(e.Origin) < e.Amount)
			return new InsufficientBalanceResult();

		var originBalance = await Dbcontext.PostEvent(e.Origin, e);
		var destinationBalance = await Dbcontext.PostEvent(e.Destination, e);

		return new TransferEventResult(e.Origin, originBalance, e.Destination, destinationBalance);
	}
}


public class TransferEventResult : IEventResult
{
	public BalanceDto Origin { get; }
	public BalanceDto Destination { get; }
	public TransferEventResult(string origin, decimal originBalance, string destination, decimal destinationBalance)
	{
		Origin = new BalanceDto(origin, originBalance);
		Destination = new BalanceDto(destination, destinationBalance);
	}
	public IResult ToHttpResult()
	{
		return Results.Created($"/balance?account_id={Origin.Id}", this);
	}
}
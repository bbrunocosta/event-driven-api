
public sealed class DepositEventResult : IEventResult
{
	public BalanceDto Destination { get; private set; }
	public DepositEventResult(string id, decimal balance)
	{
		Destination = new BalanceDto(id, balance);
	}
	public IResult ToHttpResult()
	{
		return Results.Created($"/balance?account_id={Destination.Id}", this);
	}
}
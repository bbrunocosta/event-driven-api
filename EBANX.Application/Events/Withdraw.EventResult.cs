
public class WithdrawEventResult : IEventResult
{
	public BalanceDto Origin { get; }
	public WithdrawEventResult(string id, decimal balance)
	{
		Origin = new BalanceDto(id, balance);
	}
	public IResult ToHttpResult()
	{
		return Results.Created($"/balance?account_id={Origin.Id}", this);
	}
}
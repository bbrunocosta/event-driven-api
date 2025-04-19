using EBANX.Domain.Contracts;
namespace EBANX.Domain;
public class WithdrawEventResult : IEventResult
{
	public BalanceResult Origin { get; }
	public WithdrawEventResult(string id, decimal balance)
	{
		Origin = new BalanceResult(id, balance);
	}
	public IResult ToHttpResult()
	{
		return Results.Created($"/balance?account_id={Origin.Id}", this);
	}
}
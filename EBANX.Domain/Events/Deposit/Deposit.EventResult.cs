using EBANX.Domain.Contracts;

namespace EBANX.Domain;
public sealed class DepositEventResult : IEventResult
{
	public BalanceResult Destination { get; private set; }
	public DepositEventResult(string id, decimal balance)
	{
		Destination = new BalanceResult(id, balance);
	}
	public IResult ToHttpResult()
	{
		return Results.Created($"/balance?account_id={Destination.Id}", this);
	}
}
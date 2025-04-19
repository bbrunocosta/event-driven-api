using EBANX.Domain.Contracts;

namespace EBANX.Domain;
public class TransferEventResult : IEventResult
{
	public BalanceResult Origin { get; }
	public BalanceResult Destination { get; }
	public TransferEventResult(string origin, decimal originBalance, string destination, decimal destinationBalance)
	{
		Origin = new BalanceResult(origin, originBalance);
		Destination = new BalanceResult(destination, destinationBalance);
	}
	public IResult ToHttpResult()
	{
		return Results.Created($"/balance?account_id={Origin.Id}", this);
	}
}
namespace EBANX.Domain.Contracts;
public class BalanceResult
{
	public string Id { get; private set; }
	public decimal Balance { get; private set; }

	public BalanceResult(string id, decimal balance)
	{
		Id = id;
		Balance = balance;
	}
}
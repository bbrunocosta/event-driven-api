public class BalanceDto
{
  public string Id { get; private set; }
  public decimal Balance { get; private set;}

  public BalanceDto(string id, decimal balance)
  {
    Id = id;
    Balance = balance;
  }
}
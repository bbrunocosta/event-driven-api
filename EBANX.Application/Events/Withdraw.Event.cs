public class WithdrawEvent: IEvent
{
  public string Type { get => "withdraw"; }
  public string Origin { get; set; } = string.Empty;
  public decimal Amount { get; set; }
}
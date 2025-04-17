public class DepositEvent: IEvent
{
  public string Type { get => "deposit"; }
  public string Destination { get; set; } = string.Empty;
  public decimal Amount { get; set; }
}
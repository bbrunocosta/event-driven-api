public class TransferEvent: IEvent
{
  public string Type { get => "transfer"; }
  public string Origin { get; set; } = string.Empty;
  public string Destination { get; set; } = string.Empty;
  public decimal Amount { get; set; }
}
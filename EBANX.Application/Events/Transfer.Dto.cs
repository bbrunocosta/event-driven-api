using System.ComponentModel.DataAnnotations;

[EventType("transfer")]
public class TransferDto: IEventDto
{
  [Required] [OneOf("transfer")]
  public string Type { get; set;} = string.Empty;
  [Required] public string Origin { get; set; } = string.Empty;
  [Required] public string Destination { get; set; } = string.Empty;
  [Required] public decimal Amount { get; set; }

  public IEvent ToEvent()
  {
    return new TransferEvent
    {
      Origin = Origin,
      Destination = Destination,
      Amount = Amount
    };
  }
}
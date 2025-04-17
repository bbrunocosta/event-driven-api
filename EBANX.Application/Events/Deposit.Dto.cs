using System.ComponentModel.DataAnnotations;

[EventType("deposit")]
public class DepositDto: IEventDto
{
  [Required] [OneOf("deposit")]
  public string Type { get; set;} = string.Empty;
  [Required] public string Destination { get; set; } = string.Empty;
  [Required] public decimal Amount { get; set; }

  public IEvent ToEvent()
  {
    return new DepositEvent
    {
      Destination = Destination,
      Amount = Amount
    };
  }
}
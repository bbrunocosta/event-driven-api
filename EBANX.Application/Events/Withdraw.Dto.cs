using System.ComponentModel.DataAnnotations;

[EventType("withdraw")]
public class WithdrawDto: IEventDto
{
  [Required] [OneOf("withdraw")]
  public string Type { get; set;} = string.Empty;
  [Required] public string Origin { get; set; } = string.Empty;
  [Required] public decimal Amount { get; set; }

  public IEvent ToEvent()
  {
    return new WithdrawEvent()
    {
      Origin = Origin,
      Amount = Amount
    };
  }
}
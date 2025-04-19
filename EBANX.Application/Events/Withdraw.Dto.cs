using System.ComponentModel.DataAnnotations;
public sealed class WithdrawDto: EventDto
{
  [Required] public string? Origin { get; set; }
  [Required] public decimal? Amount { get; set; }

  public override IEvent ToEvent()
  {
    return new WithdrawEvent()
    {
      Origin = Origin!,
      Amount = Amount.GetValueOrDefault()
    };
  }
}
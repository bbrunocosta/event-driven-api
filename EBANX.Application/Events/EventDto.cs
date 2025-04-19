using System.ComponentModel.DataAnnotations;

[JsonDerivedTypeAttribute(typeof(DepositDto), "deposit")]
[JsonDerivedTypeAttribute(typeof(TransferDto), "transfer")]
[JsonDerivedTypeAttribute(typeof(WithdrawDto), "withdraw")]
public class EventDto
{ 
  [Required] [OneOf("deposit", "transfer", "withdraw")]
  public string? Type { get; set; }
  public virtual IEvent ToEvent()
  {
    throw new NotImplementedException();
  }
}
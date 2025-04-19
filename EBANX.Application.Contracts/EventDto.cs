using System.ComponentModel.DataAnnotations;

[JsonDerivedTypeAttribute(typeof(DepositDto), EventNames.Deposit)]
[JsonDerivedTypeAttribute(typeof(TransferDto), EventNames.Transfer)]
[JsonDerivedTypeAttribute(typeof(WithdrawDto), EventNames.Withdraw)]
public class EventDto
{
	[Required]
	[OneOf(EventNames.Deposit, EventNames.Transfer, EventNames.Withdraw)]
	public string? Type { get; set; }
	public virtual IEvent ToEvent()
	{
		throw new NotImplementedException();
	}
}
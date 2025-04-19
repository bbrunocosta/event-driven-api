using System.ComponentModel.DataAnnotations;
public sealed class DepositDto : EventDto
{
	[Required] public string? Destination { get; set; }
	[Required] public decimal? Amount { get; set; }

	public override IEvent ToEvent()
	{
		return new DepositEvent
		{
			Destination = Destination!,
			Amount = Amount.GetValueOrDefault()
		};
	}
}
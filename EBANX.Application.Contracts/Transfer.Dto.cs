using System.ComponentModel.DataAnnotations;
using EBANX.Domain.Contracts;
namespace EBANX.Application.Contracts;
public sealed class TransferDto : EventDto
{
	[Required] public string? Origin { get; set; }
	[Required] public string? Destination { get; set; }
	[Required] public decimal? Amount { get; set; }

	public override IEvent ToEvent()
	{
		return new TransferEvent
		{
			Origin = Origin!,
			Destination = Destination!,
			Amount = Amount.GetValueOrDefault()
		};
	}
}
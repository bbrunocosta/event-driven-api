using System.ComponentModel.DataAnnotations;
using EBANX.Domain.Contracts;
namespace EBANX.Application.Contracts;
public sealed class WithdrawDto : EventDto
{
	[Required] public string? Origin { get; set; }
	[Required] public decimal? Amount { get; set; }

	public override EBANX.Domain.Contracts.IEvent ToEvent()
	{
		return new WithdrawEvent()
		{
			Origin = Origin!,
			Amount = Amount.GetValueOrDefault()
		};
	}
}
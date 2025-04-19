using System.ComponentModel.DataAnnotations;
using EBANX.Application.Validation;
using EBANX.Domain.Contracts;
using EBANX.Shared.JsonPolymorphism;
namespace EBANX.Application.Contracts;
[JsonDerivedTypeAttribute(typeof(DepositDto), EBANXEventNames.Deposit)]
[JsonDerivedTypeAttribute(typeof(TransferDto), EBANXEventNames.Transfer)]
[JsonDerivedTypeAttribute(typeof(WithdrawDto), EBANXEventNames.Withdraw)]
public class EventDto
{
	[Required]
	[OneOf(EBANXEventNames.Deposit, EBANXEventNames.Transfer, EBANXEventNames.Withdraw)]
	public string? Type { get; set; }
	public virtual IEvent ToEvent()
	{
		throw new NotImplementedException();
	}
}
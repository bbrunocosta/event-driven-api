namespace EBANX.Domain.Contracts;
public class WithdrawEvent : IEvent
{
	public string Type { get => EBANXEventNames.Withdraw; }
	public string Origin { get; set; } = string.Empty;
	public decimal Amount { get; set; }
}
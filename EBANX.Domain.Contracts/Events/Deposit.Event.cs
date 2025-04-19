namespace EBANX.Domain.Contracts;
public class DepositEvent : IEvent
{
	public string Type { get => EBANXEventNames.Deposit; }
	public string Destination { get; set; } = string.Empty;
	public decimal Amount { get; set; }
}
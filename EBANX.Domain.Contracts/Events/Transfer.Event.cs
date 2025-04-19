namespace EBANX.Domain.Contracts;
public class TransferEvent : IEvent
{
	public string Type { get => EBANXEventNames.Transfer; }
	public string Origin { get; set; } = string.Empty;
	public string Destination { get; set; } = string.Empty;
	public decimal Amount { get; set; }
}
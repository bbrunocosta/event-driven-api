public class DepositEvent : IEvent
{
	public string Type { get => EventNames.Deposit; }
	public string Destination { get; set; } = string.Empty;
	public decimal Amount { get; set; }
}
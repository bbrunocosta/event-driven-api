using EBANX.Domain.Contracts;
using EBANX.Shared.Logging;

namespace EBANX.Domain;
public class WithdrawEventHandler : IEventHandler
{
	public string Name { get; } = EBANXEventNames.Withdraw;
	private readonly IAppDbcontext Dbcontext;
	public WithdrawEventHandler(IAppDbcontext dbcontext)
	{
		Dbcontext = dbcontext;
	}
	public async Task<IEventResult> ProcessEventAsync(IEvent eventData)
	{
		if (eventData is not WithdrawEvent e)
			throw new ArgumentException("Invalid event");

		if (e.Type != Name)
			throw new ArgumentException("Invalid event");

		if (string.IsNullOrWhiteSpace(e.Origin))
			throw new ArgumentException("Invalid event");

		if (e.Amount <= 0)
			throw new ArgumentException("Amount should be greater than 0");

		if (!await Dbcontext.ContainsKey(e.Origin))
		{
			AppLogger.LogAccountNotFound(e.Origin);
			return new NotFoundEventResult();
		}

		var currentBalance = await Dbcontext.GetBalance(e.Origin);
		if (currentBalance < e.Amount)
		{
			AppLogger.LogInsufficientBalance(e.Origin, e.Amount, currentBalance.GetValueOrDefault());
			return new InsufficientBalanceResult();
		}

		var newBalance = await Dbcontext.PostEvent(e.Origin, e);
		return new WithdrawEventResult(e.Origin, newBalance);
	}
}

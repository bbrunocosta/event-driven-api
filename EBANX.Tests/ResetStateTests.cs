using System.Collections.Concurrent;
using EBANX.Application.Enpoints;
using EBANX.Data;
using EBANX.Domain.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
public class ResetStateTests
{
	[Fact]
	public async Task ResetState_ReturnsOk()
	{
		var destination = "12355";
		var amount = 540;
		var fakeDeposit = new DepositEvent() { Destination = destination, Amount = amount };
		var fakeData = new ConcurrentDictionary<string, ConcurrentQueue<IEvent>>();
		var fakeTransactions = fakeData.GetOrAdd(destination, _ => new ConcurrentQueue<IEvent>());
		fakeTransactions.Enqueue(fakeDeposit);

		var result = await AppEndPoints.ResetState(new AppDBContext(fakeData));
		Assert.IsType<ContentHttpResult>(result);
		Assert.Empty(fakeData);
	}
}
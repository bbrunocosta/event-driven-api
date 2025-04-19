using System.Collections.Concurrent;
using EBANX.Application.Enpoints;
using EBANX.Data;
using EBANX.Domain.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

public class GetBalanceTests
{
	[Fact]
	public async Task GetBalance_ReturnsBalance()
	{
		var destination = "12355";
		var amount = 540;
		var fakeDeposit = new DepositEvent() { Destination = destination, Amount = amount };
		var fakeData = new ConcurrentDictionary<string, ConcurrentQueue<IEvent>>();
		var fakeTransactions = fakeData.GetOrAdd(destination, _ => new ConcurrentQueue<IEvent>());
		fakeTransactions.Enqueue(fakeDeposit);

		var result = await AppEndPoints.GetBalance(new AppDBContext(fakeData), destination);
		Assert.IsType<Ok<decimal>>(result);

		var notFound = (Ok<decimal>)result;
		Assert.Equal(amount, notFound.Value);
	}

	[Fact]
	public async Task GetBalance_ReturnsNotFound()
	{
		var mockDb = new Mock<IAppDbcontext>();
		var result = await AppEndPoints.GetBalance(mockDb.Object, "12355");
		Assert.IsType<NotFound<decimal>>(result);

		var notFound = (NotFound<decimal>)result;
		Assert.Equal(0, notFound.Value);
	}
}
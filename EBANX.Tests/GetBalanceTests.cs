using Microsoft.AspNetCore.Http.HttpResults;
using Moq;


public class GetBalanceTests
{

  [Fact]
  public async Task GetBalance_ReturnsBalance()
  {
    var accountId = "12355";
    var accountBalance = 540;
    var mockDb = new Mock<IAppDbcontext>();
    var fakeAccounts = new Dictionary<string, decimal>(){{ accountId, accountBalance}};
    mockDb.SetupGet(x => x.Accounts).Returns(fakeAccounts);

    var result = await AppEndPoints.GetBalance(mockDb.Object, accountId);
    Assert.IsType<Ok<decimal>>(result);

    var notFound = (Ok<decimal>)result;
    Assert.Equal(accountBalance, notFound.Value);
  }

  [Fact]
  public async Task GetBalance_ReturnsNotFound()
  {
    var mockDb = new Mock<IAppDbcontext>();
    mockDb.SetupGet(x => x.Accounts).Returns(new Dictionary<string, decimal>());

    var result = await AppEndPoints.GetBalance(mockDb.Object, "12355");
    Assert.IsType<NotFound<decimal>>(result);

    var notFound = (NotFound<decimal>) result;
    Assert.Equal(0, notFound.Value);
  }
}
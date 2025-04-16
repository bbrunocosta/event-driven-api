using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
public class ResetStateTests
{
  [Fact]
  public async Task ResetState_ReturnsOk()
  {
    var mockDb = new Mock<IAppDbcontext>();
    var fakeAccounts = new Dictionary<string, decimal>(){{  "12355", 540}};
    mockDb.SetupGet(x => x.Accounts).Returns(fakeAccounts);

    var result = await AppEndPoints.ResetState(mockDb.Object);
    Assert.IsType<Ok>(result);
    Assert.Empty(fakeAccounts);
  }
}
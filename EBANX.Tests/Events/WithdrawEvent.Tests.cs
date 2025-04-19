using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

public class WithdrawEventsTests
{
  [Fact]
  public async Task WithdrawFromNonExistingAccount_ReturnsNotFound()
  {
    var origin = "12345";
    var dbContext = new AppDBContext();
    var eventHandlers = new List<IEventHandler> { new WithdrawEventHandler(dbContext) };
    var withdrawDto = new WithdrawDto { Type = "withdraw", Amount = 200, Origin = origin };
    var inputValidatorMock = new Mock<IInputValidator>();
    inputValidatorMock.Setup(x => x.Validate(new(){})).Returns(new Dictionary<string, string[]>());
    var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, withdrawDto);

    Assert.NotNull(result);
    Assert.IsType<NotFound<decimal>>(result);
    var notFound = (NotFound<decimal>) result;
    Assert.Equal(0, notFound.Value);
  }


  [Fact]
  public async Task WithdrawFromExistingAccount_ReturnsOk()
  {
    var origin = "12345";
    var dbContext = new AppDBContext();
    var eventHandlers = new List<IEventHandler> { new WithdrawEventHandler(dbContext), new DepositEventHandler(dbContext) };
    var depositDto = new DepositDto { Type = "deposit", Amount = 400, Destination = origin };
    var withdrawDto = new WithdrawDto { Type = "withdraw", Amount = 200, Origin = origin };
    var inputValidatorMock = new Mock<IInputValidator>();
    inputValidatorMock.Setup(x => x.Validate(new(){})).Returns(new Dictionary<string, string[]>());
    await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, depositDto);
    var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, withdrawDto);

    Assert.NotNull(result);
    Assert.IsType<Ok<WithdrawEventResult>>(result);
    var ok = (Ok<WithdrawEventResult>) result;
    Assert.Equal(depositDto.Amount - withdrawDto.Amount, ok.Value?.Origin.Balance);
    Assert.Equal(origin, ok.Value!.Origin.Id);
  }
}
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.VisualBasic;
using Moq;

public class DepositEventsTests
{
  [Fact]
  public async Task CreateAccountWithInitialBalance_ReturnsOK()
  {
    var dbContext = new AppDBContext();
    var eventHandlers = new List<IEventHandler> { new DepositEventHandler(dbContext) };
    var dto = new DepositDto { Type = "deposit", Amount = 100, Destination = "12345" };
    var inputValidatorMock = new Mock<IInputValidator>();
    inputValidatorMock.Setup(x => x.Validate(new(){})).Returns(new Dictionary<string, string[]>());
    var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, dto);

    Assert.NotNull(result);
    Assert.IsType<Ok<DepositEventResult>>(result);
    var ok = (Ok<DepositEventResult>) result;
    Assert.Equal(dto.Amount, ok.Value?.Destination.Balance);
    Assert.Equal(dto.Destination, ok.Value!.Destination.Id);
  }

  [Fact]
  public async Task DepositIntoExistingAccount_ReturnsOK()
  {
    var destination = "12345";
    var dbContext = new AppDBContext();
    var eventHandlers = new List<IEventHandler> { new DepositEventHandler(dbContext) };
    var depositDto1 = new DepositDto { Type = "deposit", Amount = 100, Destination = destination };
    var depositDto2 = new DepositDto { Type = "deposit", Amount = 200, Destination = destination };
    var inputValidatorMock = new Mock<IInputValidator>();
    inputValidatorMock.Setup(x => x.Validate(new(){})).Returns(new Dictionary<string, string[]>());
    await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, depositDto1);
    var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, depositDto2);

    Assert.NotNull(result);
    Assert.IsType<Ok<DepositEventResult>>(result);
    var ok = (Ok<DepositEventResult>) result;
    Assert.Equal(depositDto1.Amount + depositDto2.Amount, ok.Value?.Destination.Balance);
    Assert.Equal(destination, ok.Value!.Destination.Id);
  }
}
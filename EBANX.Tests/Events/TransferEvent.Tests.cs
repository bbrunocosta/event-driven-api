using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

public class TransferEventsTests
{

  [Fact]
  public async Task TransferToNonExistingAccount_ReturnsNotFound()
  {

    var dbContext = new AppDBContext();
    var originDto = new DepositDto { Type = "deposit", Amount = 400, Destination = "12345" };
    var eventHandlers = new List<IEventHandler> { new TransferEventHandler(dbContext), new DepositEventHandler(dbContext) };
    var transferDto = new TransferDto { Type = "transfer", Amount = 200, Origin = originDto.Destination, Destination = "54321" };
    var inputValidatorMock = new Mock<IInputValidator>();
    inputValidatorMock.Setup(x => x.Validate(new(){})).Returns(new Dictionary<string, string[]>());
    await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, originDto);
    var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, transferDto);

    Assert.NotNull(result);
    Assert.IsType<NotFound<decimal>>(result);
    var notFound = (NotFound<decimal>) result;
    Assert.Equal(0, notFound.Value);
  }

  [Fact]
  public async Task TransferFromNonExistingAccount_ReturnsNotFound()
  {

    var dbContext = new AppDBContext();
    var destinationDto = new DepositDto { Type = "deposit", Amount = 400, Destination = "54321" };
    var eventHandlers = new List<IEventHandler> { new TransferEventHandler(dbContext), new DepositEventHandler(dbContext) };
    var transferDto = new TransferDto { Type = "transfer", Amount = 200, Origin = "12345", Destination = destinationDto.Destination };
    var inputValidatorMock = new Mock<IInputValidator>();
    inputValidatorMock.Setup(x => x.Validate(new(){})).Returns(new Dictionary<string, string[]>());
    await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, destinationDto);
    var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, transferDto);

    Assert.NotNull(result);
    Assert.IsType<NotFound<decimal>>(result);
    var notFound = (NotFound<decimal>) result;
    Assert.Equal(0, notFound.Value);
  }


  [Fact]
  public async Task TransferFromExistingAccount_ReturnsOk()
  {
    var originDto = new DepositDto { Type = "deposit", Amount = 400, Destination = "12345" };
    var destinationDto = new DepositDto { Type = "deposit", Amount = 400, Destination = "54321" };
    var dbContext = new AppDBContext();
    var eventHandlers = new List<IEventHandler> { new TransferEventHandler(dbContext), new DepositEventHandler(dbContext) };
    var transferDto = new TransferDto { Type = "transfer", Amount = 200, Origin = originDto.Destination, Destination = destinationDto.Destination };
    var inputValidatorMock = new Mock<IInputValidator>();
    inputValidatorMock.Setup(x => x.Validate(new(){})).Returns(new Dictionary<string, string[]>());

    await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, originDto);
    await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, destinationDto);
    
    var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, transferDto);

    Assert.NotNull(result);
    Assert.IsType<Ok<TransferEventResult>>(result);
    var ok = (Ok<TransferEventResult>) result;
    Assert.Equal(originDto.Amount - transferDto.Amount, ok.Value?.Origin.Balance);
    Assert.Equal(destinationDto.Amount + transferDto.Amount, ok.Value?.Destination.Balance);
    Assert.Equal(originDto.Destination, ok.Value!.Origin.Id);
    Assert.Equal(destinationDto.Destination, ok.Value!.Destination.Id);
  }
}
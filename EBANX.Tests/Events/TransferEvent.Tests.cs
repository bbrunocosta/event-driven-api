using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

public class TransferEventsTests
{

  [Fact]
  public async Task TransferToNonExistingAccount_ReturnsNotFound()
  {

    var dbContext = new AppDBContext();
    var originDto = new DepositDto { Type = "deposit", Amount = 400, Destination = "12345" };
    var eventHandlers = new List<IEventHandler> { new TransferEventHandler(dbContext), new DepositEventHandler(dbContext) };
    var transferDto = new TransferDto { Type = "transfer", Amount = 200, Origin = originDto.Destination, Destination = "54321" };
    var eventDtoTypeMappingProvider = new EventDtoTypeMappingProvider();

    await AppEndPoints.PostEvent(GenerateHttpContext(originDto), eventHandlers, eventDtoTypeMappingProvider);
    var result = await AppEndPoints.PostEvent(GenerateHttpContext(transferDto), eventHandlers, eventDtoTypeMappingProvider);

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
    var eventDtoTypeMappingProvider = new EventDtoTypeMappingProvider();

    await AppEndPoints.PostEvent(GenerateHttpContext(destinationDto), eventHandlers, eventDtoTypeMappingProvider);
    var result = await AppEndPoints.PostEvent(GenerateHttpContext(transferDto), eventHandlers, eventDtoTypeMappingProvider);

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
    var eventDtoTypeMappingProvider = new EventDtoTypeMappingProvider();
    
    await AppEndPoints.PostEvent(GenerateHttpContext(originDto), eventHandlers, eventDtoTypeMappingProvider);
    await AppEndPoints.PostEvent(GenerateHttpContext(destinationDto), eventHandlers, eventDtoTypeMappingProvider);
    
    var result = await AppEndPoints.PostEvent(GenerateHttpContext(transferDto), eventHandlers, eventDtoTypeMappingProvider);

    Assert.NotNull(result);
    Assert.IsType<Ok<TransferEventResult>>(result);
    var ok = (Ok<TransferEventResult>) result;
    Assert.Equal(originDto.Amount - transferDto.Amount, ok.Value?.Origin.Balance);
    Assert.Equal(destinationDto.Amount + transferDto.Amount, ok.Value?.Destination.Balance);
    Assert.Equal(originDto.Destination, ok.Value!.Origin.Id);
    Assert.Equal(destinationDto.Destination, ok.Value!.Destination.Id);
  }

  private HttpContext GenerateHttpContext<T>(T dto)
  {
    var json = JsonSerializer.Serialize(dto);
    var bodyStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
    bodyStream.Seek(0, SeekOrigin.Begin);

    var context = new DefaultHttpContext();
    context.Request.Body = bodyStream;
    context.Request.ContentType = "application/json";
    return context;
  }
}
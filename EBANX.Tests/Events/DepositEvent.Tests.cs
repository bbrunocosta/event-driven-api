using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

public class DepositEventsTests
{
  [Fact]
  public async Task CreateAccountWithInitialBalance_ReturnsOK()
  {
    var dbContext = new AppDBContext();
    var eventHandlers = new List<IEventHandler> { new DepositEventHandler(dbContext) };
    var dto = new DepositDto { Type = "deposit", Amount = 100, Destination = "12345" };
    var json = JsonSerializer.Serialize(dto);
    var bodyStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
    bodyStream.Seek(0, SeekOrigin.Begin);

    var context = new DefaultHttpContext();
    context.Request.Body = bodyStream;
    context.Request.ContentType = "application/json";

    var eventDtoTypeMappingProvider = new EventDtoTypeMappingProvider();


    var result = await AppEndPoints.PostEvent(context, eventHandlers, eventDtoTypeMappingProvider);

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
    var eventDtoTypeMappingProvider = new EventDtoTypeMappingProvider();
    await AppEndPoints.PostEvent(GenerateHttpContext(depositDto1), eventHandlers, eventDtoTypeMappingProvider);
    var result = await AppEndPoints.PostEvent(GenerateHttpContext(depositDto2), eventHandlers, eventDtoTypeMappingProvider);

    Assert.NotNull(result);
    Assert.IsType<Ok<DepositEventResult>>(result);
    var ok = (Ok<DepositEventResult>) result;
    Assert.Equal(depositDto1.Amount + depositDto2.Amount, ok.Value?.Destination.Balance);
    Assert.Equal(destination, ok.Value!.Destination.Id);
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
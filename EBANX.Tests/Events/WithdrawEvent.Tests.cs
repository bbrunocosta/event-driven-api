using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

public class WithdrawEventsTests
{
  [Fact]
  public async Task WithdrawFromNonExistingAccount_ReturnsNotFound()
  {
    var origin = "12345";
    var dbContext = new AppDBContext();
    var eventHandlers = new List<IEventHandler> { new WithdrawEventHandler(dbContext) };
    var withdrawDto = new WithdrawDto { Type = "withdraw", Amount = 200, Origin = origin };
    var eventDtoTypeMappingProvider = new EventDtoTypeMappingProvider();
    var result = await AppEndPoints.PostEvent(GenerateHttpContext(withdrawDto), eventHandlers, eventDtoTypeMappingProvider);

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
    var eventDtoTypeMappingProvider = new EventDtoTypeMappingProvider();
    await AppEndPoints.PostEvent(GenerateHttpContext(depositDto), eventHandlers, eventDtoTypeMappingProvider);
    var result = await AppEndPoints.PostEvent(GenerateHttpContext(withdrawDto), eventHandlers, eventDtoTypeMappingProvider);

    Assert.NotNull(result);
    Assert.IsType<Ok<WithdrawEventResult>>(result);
    var ok = (Ok<WithdrawEventResult>) result;
    Assert.Equal(depositDto.Amount - withdrawDto.Amount, ok.Value?.Origin.Balance);
    Assert.Equal(origin, ok.Value!.Origin.Id);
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
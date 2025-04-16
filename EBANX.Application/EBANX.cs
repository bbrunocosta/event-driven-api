public interface IEvent
{ 
  string Type { get; } 
}

public interface IEventDto
{
  string Type { get; }
  IEvent ToEvent();
}

public interface IEventResult 
{
  IResult ToHttpResult();
}

public interface IAppDbcontext 
{
  IDictionary<string, decimal> Accounts { get; }
}

public interface IEventHandler
{
  string Name { get; protected set; }
  Task<IEventResult> ProcessEventAsync(IEvent eventData);
}


public class AppDBContext: IAppDbcontext
{
  public IDictionary<string, decimal> Accounts { get; } = new Dictionary<string, decimal>();
}


public static class AppEndPoints
{
  public static Task<IResult> ResetState(IAppDbcontext dbcontext)
  {
    dbcontext.Accounts.Clear();
    return Task.FromResult(Results.Ok());
  }

  public static Task<IResult> GetBalance(IAppDbcontext dbcontext, string accountId)
  {
    if(dbcontext.Accounts.TryGetValue(accountId, out var balance))
    {
      return Task.FromResult(Results.Ok(balance));
    }

    return Task.FromResult(Results.NotFound<decimal>(0));
  }

  public static Task<IResult> PostEvent(IEnumerable<IEventHandler> eventHandlers, IEventDto httpRequestBody)
   => throw new NotImplementedException();
}
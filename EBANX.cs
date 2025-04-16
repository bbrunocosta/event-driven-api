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
  IDictionary<string, decimal> accounts { get; }
}

public interface IEventHandler
{
  string Name { get; protected set; }
  Task<IEventResult> ProcessEventAsync(IEvent eventData);
}

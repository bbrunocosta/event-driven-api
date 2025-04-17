
public class NotFoundEventResult() : IEventResult
{
  public IResult ToHttpResult() => Results.NotFound(0);
}
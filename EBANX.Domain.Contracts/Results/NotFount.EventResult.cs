namespace EBANX.Domain.Contracts;
public class NotFoundEventResult() : IEventResult
{
	public IResult ToHttpResult() => Results.NotFound((decimal)0);
}
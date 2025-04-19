public class InsufficientBalanceResult() : IEventResult
{
	public IResult ToHttpResult() => Results.UnprocessableEntity((decimal)0);
}
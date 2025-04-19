namespace EBANX.Domain.Contracts;
public interface IEventResult
{
	IResult ToHttpResult();
}
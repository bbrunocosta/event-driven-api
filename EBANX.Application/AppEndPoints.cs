using EBANX.Application.Contracts;
using EBANX.Application.Validation;
using EBANX.Domain.Contracts;
using EBANX.Shared.Logging;

namespace EBANX.Application.Enpoints;
public static class AppEndPoints
{
	public static async Task<IResult> ResetState(IAppDbcontext dbcontext)
	{
		await dbcontext.Clear();
		AppLogger.LogResetState();
		return Results.Text("OK", "text/plain", statusCode: 200);
	}

	public static async Task<IResult> GetBalance(IAppDbcontext dbcontext, string account_id)
	{
		var balance = await dbcontext.GetBalance(account_id);
		if (balance == null) return Results.NotFound<decimal>(0);
		return Results.Ok(balance.GetValueOrDefault());
	}
	public static async Task<IResult> PostEvent(IInputValidator inputValidator, IEnumerable<IEventHandler> eventHandlers, EventDto httpRequestBody)
	{
		var errors = inputValidator.Validate(httpRequestBody);
		if (errors != null)
		{
			AppLogger.LogValidationErrors(errors);
			return Results.ValidationProblem(errors);
		}

		var eventDto = httpRequestBody.ToEvent();
		AppLogger.LogEventReceived(eventDto.Type, eventDto);

		var eventHandler = eventHandlers.FirstOrDefault(x => x.Name == eventDto.Type)
		?? throw new InvalidOperationException("Missing handler for event of type: " + eventDto.Type);

		var result = await eventHandler.ProcessEventAsync(eventDto);
		AppLogger.LogEventResult(eventDto.Type, result);
		return result.ToHttpResult();
	}
}
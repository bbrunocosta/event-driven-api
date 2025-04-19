using System.Collections.Concurrent;
using Microsoft.AspNetCore.Http.HttpResults;


public interface IEvent
{
	string Type { get; }
}







public interface IEventResult
{
	IResult ToHttpResult();
}

public interface IEventHandler
{
	string Name { get; }
	Task<IEventResult> ProcessEventAsync(IEvent eventData);
}
public interface IAppDbcontext
{
	Task<bool> ContainsKey(string key);
	Task Clear();
	Task<decimal> PostEvent(string id, IEvent eventData);
	Task<decimal?> GetBalance(string id);
}

public class AppDBContext : IAppDbcontext
{
	private readonly ReaderWriterLockSlim _rwLock = new();
	private ConcurrentDictionary<string, ConcurrentQueue<IEvent>> TransactionEvents { get; }

	public AppDBContext(ConcurrentDictionary<string, ConcurrentQueue<IEvent>>? data = null)
	{
		TransactionEvents = data ?? [];
	}
	public Task<bool> ContainsKey(string key) => Task.FromResult(TransactionEvents.ContainsKey(key));
	public Task Clear()
	{
		_rwLock.EnterWriteLock();
		try
		{
			TransactionEvents.Clear();
		}
		finally
		{
			_rwLock.ExitWriteLock();
		}
		return Task.CompletedTask;
	}


	public Task<decimal?> GetBalance(string id)
	{
		_rwLock.EnterReadLock();
		try
		{
			if (TransactionEvents.TryGetValue(id, out var transactions))
			{
				var balance = transactions.Sum(e => e switch
				{
					DepositEvent d => d.Amount,
					WithdrawEvent w => -w.Amount,
					TransferEvent t => t.Origin == id ? -t.Amount : t.Destination == id ? t.Amount : 0,
					_ => throw new NotImplementedException(),
				});

				return Task.FromResult<decimal?>(balance);
			}
			return Task.FromResult<decimal?>(null);
		}
		finally
		{
			_rwLock.ExitReadLock();
		}
	}

	public Task<decimal> PostEvent(string id, IEvent eventData)
	{
		_rwLock.EnterReadLock();
		try
		{
			var transactions = TransactionEvents.GetOrAdd(id, _ => new ConcurrentQueue<IEvent>());
			transactions.Enqueue(eventData);

			var balance = transactions.Sum(e => e switch
			{
				DepositEvent d => d.Amount,
				WithdrawEvent w => -w.Amount,
				TransferEvent t => t.Origin == id ? -t.Amount : t.Destination == id ? t.Amount : 0,
				_ => throw new NotImplementedException(),
			});
			return Task.FromResult(balance);
		}
		finally
		{
			_rwLock.ExitReadLock();
		}
	}
}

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
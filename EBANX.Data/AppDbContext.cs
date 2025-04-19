using System.Collections.Concurrent;
using EBANX.Domain.Contracts;

namespace EBANX.Data;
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

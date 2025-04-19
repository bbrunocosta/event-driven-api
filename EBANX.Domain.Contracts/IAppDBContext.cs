namespace EBANX.Domain.Contracts;
public interface IAppDbcontext
{
	Task<bool> ContainsKey(string key);
	Task Clear();
	Task<decimal> PostEvent(string id, IEvent eventData);
	Task<decimal?> GetBalance(string id);
}
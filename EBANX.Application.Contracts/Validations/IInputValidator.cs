public interface IInputValidator
{
	IDictionary<string, string[]> Validate(object instance);
}

namespace EBANX.Application.Validation;
public interface IInputValidator
{
	IDictionary<string, string[]> Validate(object instance);
}

namespace EBANX.Application.Validation;

public static class InputValidatorExtensions
{
	public static void AddInputValidator(this IServiceCollection services)
	{
		services.AddTransient<IInputValidator, InputValidator>();
	}
}

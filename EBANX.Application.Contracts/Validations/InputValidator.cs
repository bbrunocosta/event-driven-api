using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace EBANX.Application.Validation;
public class InputValidator : IInputValidator
{
	private readonly JsonSerializerOptions _jsonOptions;
	private readonly IServiceProvider _serviceProvider;

	public InputValidator(IServiceProvider serviceProvider, IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions> options)
	{
		_jsonOptions = options.Value.SerializerOptions;
		_serviceProvider = serviceProvider;
	}

	public IDictionary<string, string[]> Validate(object instance)
	{
		var context = new ValidationContext(instance, _serviceProvider, null);
		var results = new List<ValidationResult>();
		bool isValid = Validator.TryValidateObject(instance, context, results, validateAllProperties: true);

		if (isValid) return null!;

		var propertyNamingPolicy = _jsonOptions?.PropertyNamingPolicy;

		return results
		.GroupBy(r => r.MemberNames.FirstOrDefault() ?? string.Empty)
		.ToDictionary(
			g => string.IsNullOrEmpty(g.Key) ? g.Key : propertyNamingPolicy?.ConvertName(g.Key) ?? g.Key,
			g => g.Select(e => e.ErrorMessage?.Replace(g.Key, propertyNamingPolicy?.ConvertName(g.Key) ?? g.Key) ?? "Invalid value.").ToArray()
		);
	}
}

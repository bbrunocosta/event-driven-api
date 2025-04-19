using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

public class OneOfAttribute : ValidationAttribute
{
	private readonly string[] _allowedValues;

	public OneOfAttribute(params string[] allowedValues)
	{
		_allowedValues = allowedValues;
	}
	protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
	{

		var namingPolicy = validationContext
			.GetService<IOptions<Microsoft.AspNetCore.Http.Json.JsonOptions>>()?
			.Value?
			.SerializerOptions?
			.PropertyNamingPolicy;


		var camelCaseFieldName = namingPolicy?.ConvertName(validationContext.MemberName ?? validationContext.DisplayName);

		Console.WriteLine(camelCaseFieldName);
		if (value is string strValue)
		{
			if (_allowedValues.Contains(strValue))
			{
				return ValidationResult.Success;
			}
			else
			{
				return new ValidationResult(
					$"The field {camelCaseFieldName} must be one of: {string.Join(", ", _allowedValues)}.",
					[validationContext.MemberName!]
				);
			}
		}

		return new ValidationResult(
			$"The field {camelCaseFieldName} must be a string.",
			[validationContext.MemberName!]
		);
	}
}

using System.ComponentModel.DataAnnotations;

public class OneOfAttribute : ValidationAttribute
{
    private readonly string[] _allowedValues;

    public OneOfAttribute(params string[] allowedValues)
    {
      _allowedValues = allowedValues;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string strValue)
        {
            if (_allowedValues.Contains(strValue))
            {
              return ValidationResult.Success;
            }
            else
            {
              return new ValidationResult($"The field {validationContext.DisplayName} must be one of: {string.Join(", ", _allowedValues)}.");
            }
        }

        return new ValidationResult($"The field {validationContext.DisplayName} must be a string.");
    }
}

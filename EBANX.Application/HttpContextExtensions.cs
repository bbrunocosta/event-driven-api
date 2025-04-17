using System.ComponentModel.DataAnnotations;
using System.Text.Json;
public static class HttpContextExtensions
{
  private static readonly JsonSerializerOptions _jsonOptions = new()
  {
    PropertyNameCaseInsensitive = true
  };

  public static async Task<(bool IsValid, IEventDto? EventDto, IResult? ErrorResult)> ReadEventDtoAsync(
    this HttpContext context, 
    IEventDtoTypeMappingProvider eventDtoProvider)
  {
    using var reader = new StreamReader(context.Request.Body);
    var body = await reader.ReadToEndAsync();

    if (string.IsNullOrWhiteSpace(body))
    {
        return (false, null, Results.BadRequest("Empty body."));
    }

    using var doc = JsonDocument.Parse(body);
    var root = doc.RootElement;

    if (!root.TryGetProperty("Type", out var typeProperty))
    {
        return (false, null, Results.BadRequest("Missing 'Type' property."));
    }

    var typeName = typeProperty.GetString();
    if (typeName == null || !eventDtoProvider.TryGetValue(typeName, out var targetType))
    {
      return (false, null, Results.BadRequest($"Unknown event type: {typeName}"));
    }

    var httpRequestBody = JsonSerializer.Deserialize(body, targetType, _jsonOptions);

    if (httpRequestBody == null)
    {
      return (false, null, Results.BadRequest("Failed to deserialize body."));
    }

    var validationContext = new ValidationContext(httpRequestBody);
    var validationResults = new List<ValidationResult>();
    bool isValid = Validator.TryValidateObject(httpRequestBody, validationContext, validationResults, validateAllProperties: true);

    if (!isValid)
    {
      var errors = validationResults
      .GroupBy(e => e.MemberNames.FirstOrDefault() ?? string.Empty)
      .ToDictionary(
          g => g.Key,
          g => g.Select(e => e.ErrorMessage ?? "Invalid value.").ToArray()
      );

      return (false, null, Results.ValidationProblem(errors));
    }

    return (true, (IEventDto) httpRequestBody, null);
  }
}

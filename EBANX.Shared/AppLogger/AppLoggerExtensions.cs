using System.Diagnostics;
using System.Text.Json;

namespace EBANX.Shared.Logging;
public static class AppLogger
{
	private static ILogger<LoggingScope>? _logger = null;
	private class LoggingScope { }
	public static void UseAppLogger(this WebApplication app)
	{
		app.UseRequestLogging();
		var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
		_logger = loggerFactory.CreateLogger<LoggingScope>();
	}

	public static void UseRequestLogging(this WebApplication app)
	{
		app.Use(async (context, next) =>
		{
			var stopwatch = Stopwatch.StartNew();
			var method = context.Request.Method;
			var path = context.Request.Path;
			var queryString = context.Request.QueryString.ToString();

			AppLogger.LogReceivedRequest(method, path, queryString);

			await next();

			stopwatch.Stop();
			var statusCode = context.Response.StatusCode;

			AppLogger.LogRequestCompleted(method, path, queryString, statusCode, stopwatch.ElapsedMilliseconds);
		});
	}
	public static void LogValidationErrors(IDictionary<string, string[]> errors)
	{
		_logger?.LogWarning("Input validation failed. Errors: {@Errors}", JsonSerializer.Serialize(errors));
	}

	public static void LogReceivedRequest(string method, string path, string query)
	{
		_logger?.LogInformation("Incoming request: {Method} {Path}{QueryString}", method, path, query);
	}

	public static void LogRequestCompleted(string method, string path, string query, int statusCode, long elapsedMilliseconds)
	{
		_logger?.LogInformation(
			"Request completed: {Method} {Path}{QueryString} => {StatusCode} in {ElapsedMilliseconds}ms",
			method,
			path,
			query,
			statusCode,
			elapsedMilliseconds
		);
	}

	public static void LogEventReceived(string eventType, object eventData)
	{
		_logger?.LogInformation(
			"Event received. Type: {EventType}, Data: {@EventData}",
			eventType, JsonSerializer.Serialize(eventData)
		);
	}

	public static void LogEventResult(string eventType, object eventResult)
	{
		_logger?.LogInformation(
			"Event {@eventType} result: {@EventResult}",
			eventType, JsonSerializer.Serialize(eventResult)
		);
	}

	public static void LogAccountNotFound(string accountId)
	{
		_logger?.LogWarning(
			"Account not found. AccountId: {AccountId}",
			accountId
		);
	}


	public static void LogInsufficientBalance(string originId, decimal attemptedAmount, decimal currentBalance)
	{
		_logger?.LogWarning(
			"Insufficient balance. OriginId: {OriginId}, AttemptedAmount: {AttemptedAmount}, CurrentBalance: {CurrentBalance}",
			originId, attemptedAmount, currentBalance
		);
	}


	public static void LogUnhandledException(Exception ex)
	{
		_logger?.LogError(ex, "Unhandled exception occurred.");
	}

	public static void LogResetState()
	{
		_logger?.LogInformation("Application state reset successfully.");
	}
}

using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
public static class ExceptionHandlerExtensions
{
	public static void AddExceptionHandler(this WebApplication app)
	{
		app.UseExceptionHandler(errorApp =>
		{
			errorApp.Run(async context =>
			{
				var exceptionHandler = context.Features.Get<IExceptionHandlerPathFeature>();
				var exception = exceptionHandler?.Error;
				AppLogger.LogUnhandledException(exception!);

				if (exception is BadHttpRequestException badHttpRequestException
					&& badHttpRequestException.InnerException is JsonException jsonException)
				{
					var errorMessage = jsonException.InnerException?.Message ?? jsonException.Message;

					var problemDetails = new ValidationProblemDetails(new Dictionary<string, string[]>
						{
							{ "body", new[] { errorMessage } }
						})
					{
						Status = StatusCodes.Status400BadRequest,
						Title = "Invalid request body",
						Detail = "One or more errors occurred while parsing the request body.",
						Instance = context.Request.Path
					};

					context.Response.StatusCode = StatusCodes.Status400BadRequest;
					context.Response.ContentType = "application/json";
					await context.Response.WriteAsJsonAsync(problemDetails);
					return;
				}

				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				context.Response.ContentType = "application/json";

				var internalError = new ProblemDetails
				{
					Status = StatusCodes.Status500InternalServerError,
					Title = "Internal server error",
					Detail = "An unexpected error occurred. Please try again later.",
					Instance = context.Request.Path
				};

				await context.Response.WriteAsJsonAsync(internalError);
			});
		});
	}
}
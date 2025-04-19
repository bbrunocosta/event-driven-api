

using EBANX.Application.Contracts;
using EBANX.Application.Enpoints;
using EBANX.Application.Validation;
using EBANX.Data;
using EBANX.Domain;
using EBANX.Domain.Contracts;
using EBANX.Shared.JsonPolymorphism;
using EBANX.Shared.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IAppDbcontext, AppDBContext>();
builder.Services.AddSingleton<IEventHandler, DepositEventHandler>();
builder.Services.AddSingleton<IEventHandler, WithdrawEventHandler>();
builder.Services.AddSingleton<IEventHandler, TransferEventHandler>();

builder.Services.AddInputValidator();
builder.Services.AddJsonPolymorphism<EventDto>();

var app = builder.Build();
app.UseAppLogger();
app.AddExceptionHandler();

app.MapPost("/event", AppEndPoints.PostEvent);
app.MapPost("/reset", AppEndPoints.ResetState);
app.MapGet("/balance", AppEndPoints.GetBalance);

app.Run();

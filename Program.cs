var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IAppDbcontext, AppDBContext>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

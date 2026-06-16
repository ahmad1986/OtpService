using OtpService.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseGlobalExceptionHandler();

app.MapGet("/", () => "Hello World!");

app.Run();

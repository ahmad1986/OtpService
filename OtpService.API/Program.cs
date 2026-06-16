using OtpService.Application.DTOs;
using OtpService.Application.Interfaces;
using OtpService.Application.Services;
using OtpService.Application.Settings;
using OtpService.Domain.Interfaces;
using OtpService.Infrastructure.Generators;
using OtpService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IOtpRepository, InMemoryOtpRepository>();
builder.Services.AddSingleton<IOtpGenerator, DefaultOtpGenerator>();
builder.Services.AddSingleton(new OtpSettings());
builder.Services.AddTransient<OtpAppService>();

var app = builder.Build();

app.MapPost("/api/otp/generate", async (GenerateOtpRequest request, OtpAppService service) =>
    Results.Ok(await service.GenerateAsync(request)));

app.MapPost("/api/otp/validate", async (ValidateOtpRequest request, OtpAppService service) =>
    Results.Ok(await service.ValidateAsync(request)));

app.Run();

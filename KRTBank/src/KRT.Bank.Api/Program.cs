using KRT.Bank.Application.Services;
using KRT.Bank.Domain.Repositories;
using KRT.Bank.Infrastructure.Persistence;
using KRT.Bank.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        "Host=postgres;Port=5432;Database=krtbank;Username=postgres;Password=postgres"));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "redis:6379";
});

builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<AccountService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/api/accounts", async (AccountService service) =>
{
    return await service.GetAllAsync();
});

app.MapGet("/api/accounts/{id}", async (Guid id, AccountService service) =>
{
    return await service.GetByIdAsync(id);
});

app.MapPost("/api/accounts", async (CreateAccountRequest request, AccountService service) =>
{
    await service.CreateAsync(request.HolderName, request.CPF);

    return Results.Created();
});

app.MapPut("/api/accounts/{id}", async (
    Guid id,
    UpdateAccountRequest request,
    AccountService service) =>
{
    await service.UpdateAsync(id, request.HolderName);

    return Results.Ok();
});

app.MapDelete("/api/accounts/{id}", async (
    Guid id,
    AccountService service) =>
{
    await service.DeleteAsync(id);

    return Results.Ok();
});

app.Run();

public record CreateAccountRequest(string HolderName, string CPF);
public record UpdateAccountRequest(string HolderName);
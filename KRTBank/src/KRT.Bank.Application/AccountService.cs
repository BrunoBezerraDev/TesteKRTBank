using System.Text.Json;
using KRT.Bank.Domain.Entities;
using KRT.Bank.Domain.Repositories;
using Microsoft.Extensions.Caching.Distributed;

namespace KRT.Bank.Application.Services;

public class AccountService
{
    private readonly IAccountRepository _repository;
    private readonly IDistributedCache _cache;

    public AccountService(
        IAccountRepository repository,
        IDistributedCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<List<Account>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Account?> GetByIdAsync(Guid id)
    {
        var cacheKey = $"account:{id}";

        var cache = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cache))
            return JsonSerializer.Deserialize<Account>(cache);

        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            return null;

        await _cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(account),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
            });

        return account;
    }

    public async Task CreateAsync(string holderName, string cpf)
    {
        var account = new Account(holderName, cpf);

        await _repository.CreateAsync(account);

        Console.WriteLine($"EVENT: AccountCreated => {account.Id}");
    }

    public async Task UpdateAsync(Guid id, string holderName)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            throw new Exception("Account not found");

        account.Update(holderName);

        await _repository.UpdateAsync(account);

        await _cache.RemoveAsync($"account:{id}");

        Console.WriteLine($"EVENT: AccountUpdated => {account.Id}");
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);

        await _cache.RemoveAsync($"account:{id}");

        Console.WriteLine($"EVENT: AccountDeleted => {id}");
    }
}
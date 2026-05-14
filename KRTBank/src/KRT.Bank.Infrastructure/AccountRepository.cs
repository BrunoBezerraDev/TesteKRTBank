using KRT.Bank.Domain.Entities;
using KRT.Bank.Domain.Repositories;
using KRT.Bank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KRT.Bank.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;

    public AccountRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(Account account)
    {
        await _context.Accounts.AddAsync(account);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var account = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == id);

        if (account is null)
            return;

        _context.Accounts.Remove(account);

        await _context.SaveChangesAsync();
    }

    public async Task<List<Account>> GetAllAsync()
    {
        return await _context.Accounts.ToListAsync();
    }

    public async Task<Account?> GetByIdAsync(Guid id)
    {
        return await _context.Accounts.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateAsync(Account account)
    {
        _context.Accounts.Update(account);

        await _context.SaveChangesAsync();
    }
}
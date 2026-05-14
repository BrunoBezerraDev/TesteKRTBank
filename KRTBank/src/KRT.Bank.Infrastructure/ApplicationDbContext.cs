using KRT.Bank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KRT.Bank.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();
}
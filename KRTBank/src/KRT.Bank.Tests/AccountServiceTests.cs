using FluentAssertions;
using KRT.Bank.Application.Services;
using KRT.Bank.Domain.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Moq;

namespace KRT.Bank.Tests;

public class AccountServiceTests
{
    [Fact]
    public async Task Should_Create_Account()
    {
        var repository = new Mock<IAccountRepository>();
        var cache = new Mock<IDistributedCache>();

        var service = new AccountService(repository.Object, cache.Object);

        await service.CreateAsync("Bruno", "12345678900");

        repository.Verify(x =>
            x.CreateAsync(It.IsAny<KRT.Bank.Domain.Entities.Account>()),
            Times.Once);

        true.Should().BeTrue();
    }
}
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Infrastructure.Services;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using NSubstitute.ExceptionExtensions;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class PersistenceHealthCheckTests() : BaseTest<PersistenceHealthCheckTestsGivenContext>(static t => new(t))
{
    [Fact]
    public async Task CheckHealthAsync_ShouldReturnHealthy_WhenCanConnect()
    {
        Given
            .New<string>(out var providerNameVar)
            .HealthCheckContext(out var contextVar)
            .Sut(out var sutVar, providerNameVar, database => database.CanConnectAsync(Cancellation.Token).Returns(true));

        var then = await When
            .InvokedAsync(sutVar, contextVar, static (sut, context, t) => sut.CheckHealthAsync(context, t));

        then
            .Result(providerNameVar, static (actual, providerName) =>
            {
                actual.Status.Should().Be(HealthStatus.Healthy);
                actual.Description.Should().Be("Database is healthy");
                actual.Data.Should().Contain("provider", providerName);
            });
    }

    [Fact]
    public async Task CheckHealthAsync_ShouldReturnDegraded_WhenCannotConnect()
    {
        Given
            .New<string>(out var providerNameVar)
            .HealthCheckContext(out var contextVar)
            .Sut(out var sutVar, providerNameVar, database => database.CanConnectAsync(Cancellation.Token).Returns(false));

        var then = await When
            .InvokedAsync(sutVar, contextVar, static (sut, context, t) => sut.CheckHealthAsync(context, t));

        then
            .Result(providerNameVar, contextVar, static (actual, providerName, context) =>
            {
                actual.Status.Should().Be(context.Registration.FailureStatus);
                actual.Description.Should().Be("Cannot connect to the database");
                actual.Data.Should().Contain("provider", providerName);
            });
    }

    [Fact]
    public async Task CheckHealthAsync_ShouldReturnDegraded_WhenThrows()
    {
        Given
            .New<string>(out var providerNameVar)
            .HealthCheckContext(out var contextVar)
            .Sut(out var sutVar, providerNameVar, database => database.CanConnectAsync(Cancellation.Token).ThrowsAsync<InvalidOperationException>());

        var then = await When
            .InvokedAsync(sutVar, contextVar, static (sut, context, t) => sut.CheckHealthAsync(context, t));

        then
            .Result(providerNameVar, contextVar, static (actual, providerName, context) =>
            {
                actual.Status.Should().Be(context.Registration.FailureStatus);
                actual.Description.Should().Be("Failed to perform healthcheck");
                actual.Data.Should().Contain("provider", providerName);
                actual.Exception.Should().BeOfType<InvalidOperationException>();
            });
    }
}

public sealed class PersistenceHealthCheckTestsGivenContext(BaseTest test) : GivenContext<PersistenceHealthCheckTestsGivenContext>(test)
{
    private readonly DbContextFactory _factory = new(new SubstitutionDbContextFactory());
    private readonly TimeProvider _timeProvider = new FixedTimeProvider(TimeProvider.System);

    internal PersistenceHealthCheckTestsGivenContext HealthCheckContext(out IVariable<HealthCheckContext> context) =>
        New(out context, () => new()
        {
            Registration = new(Create<string>(), Substitute.For<IHealthCheck>(), HealthStatus.Degraded, []),
        });

    internal PersistenceHealthCheckTestsGivenContext Sut(out IVariable<PersistenceHealthCheck> sut, IVariable<string> providerName, Action<DatabaseFacade> setup) =>
        New(out sut, providerName, name => CreateSut(name, setup));

    private PersistenceHealthCheck CreateSut(string providerName, Action<DatabaseFacade> setup)
    {
        var context = _factory.CreateInMemory<DatabaseContext>(_timeProvider);
        var database = Substitute.For<DatabaseFacade>(context);
        database.ProviderName.Returns(providerName);
        context.Database.Returns(database);
        setup(database);
        return new(context);
    }
}

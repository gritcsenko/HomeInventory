using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Events;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.Persistence.Models;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using HomeInventory.Infrastructure.UserManagement.Models.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class OutboxMessageConfigurationTests() : BaseTest<OutboxMessageConfigurationTestsGivenContext>(static t => new(t))
{
    [Fact]
    public void UserModel_Should_HavePrimaryKey()
    {
        Given
            .New<ModelBuilder>(out var builderVar, static () => new())
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, builderVar, static (sut, builder) => builder.ApplyConfiguration(sut));

        then
            .Result(static actual =>
            {
                var type = actual.FinalizeModel().FindRuntimeEntityType(typeof(OutboxMessage));
                type.Should().NotBeNull();
                var primaryKey = type.FindPrimaryKey();
                primaryKey.Should().NotBeNull();
                primaryKey.Properties.Should().ContainSingle(static x => x.Name == nameof(OutboxMessage.Id));
            });
    }

    [Fact]
    public void UserModel_Should_HaveContentConfigured()
    {
        Given
            .New<User>(out var userVar)
            .UserCreated(out var eventVar, userVar)
            .New<ModelBuilder>(out var builderVar, static () => new())
            .Sut(out var sutVar);

        var then = When
            .Invoked(sutVar, builderVar, static (sut, builder) => builder.ApplyConfiguration(sut));

        then
            .Result(eventVar, static (actual, domainEvent) =>
            {
                var type = actual.FinalizeModel().FindRuntimeEntityType(typeof(OutboxMessage));
                type.Should().NotBeNull();
                var property = type.FindProperty(nameof(OutboxMessage.Content));
                property.Should().NotBeNull();
                var converter = property.GetValueConverter();
                converter.Should().NotBeNull();
                converter.ConvertToProvider(domainEvent).Should().NotBeNull();
            });
    }

    [Fact]
    public void Content_Should_NotContainPasswordHash()
    {
        Given
            .New<User>(out var userVar)
            .UserCreated(out var eventVar, userVar)
            .Sut(out var configurationVar)
            .ContentConverter(out var sutVar, configurationVar);

        var then = When
            .Invoked(sutVar, eventVar, static (sut, domainEvent) => sut.ConvertToProviderTyped(domainEvent));

        then
            .Result(userVar, static (actual, user) => actual.Should().NotContain(user.PasswordHash));
    }

    [Fact]
    public void Content_Should_BeReadBack()
    {
        Given
            .New<User>(out var userVar)
            .UserCreated(out var eventVar, userVar)
            .Sut(out var configurationVar)
            .ContentConverter(out var sutVar, configurationVar)
            .New(out var storedVar, sutVar, eventVar, static (sut, domainEvent) => sut.ConvertToProviderTyped(domainEvent));

        var then = When
            .Invoked(sutVar, storedVar, static (sut, stored) => sut.ConvertFromProviderTyped(stored));

        then
            .Result(eventVar, static (actual, expected) => actual.Should().Be(expected));
    }
}

public sealed class OutboxMessageConfigurationTestsGivenContext : GivenContext<OutboxMessageConfigurationTestsGivenContext>
{
    private static readonly PolymorphicDomainEventTypeResolver _typeResolver = new([new DomainEventJsonTypeInfo(typeof(UserCreatedDomainEvent)),
    ]);

    public OutboxMessageConfigurationTestsGivenContext(BaseTest test)
        : base(test) =>
        test.Fixture.CustomizeId<UserId>();

    internal OutboxMessageConfigurationTestsGivenContext Sut(out IVariable<OutboxMessageConfiguration> sut) =>
        New(out sut, static () => new(OutboxDatabaseConfigurationApplier.CreateOptions(_typeResolver)));

    internal OutboxMessageConfigurationTestsGivenContext UserCreated(out IVariable<UserCreatedDomainEvent> domainEvent, IVariable<User> user) =>
        New(out domainEvent, user, u => new(IdSuppliers.Ulid, DateTime, u));

    internal OutboxMessageConfigurationTestsGivenContext ContentConverter(out IVariable<ValueConverter<IDomainEvent, string>> converter, IVariable<OutboxMessageConfiguration> configuration) =>
        New(out converter, configuration, static c => CreateContentConverter(c));

    private static ValueConverter<IDomainEvent, string> CreateContentConverter(OutboxMessageConfiguration configuration)
    {
        var type = new ModelBuilder().Entity<OutboxMessage>();
        configuration.Configure(type);
        return type.Property(static x => x.Content).Metadata.GetValueConverter()
            .Should().BeAssignableTo<ValueConverter<IDomainEvent, string>>().Subject;
    }
}

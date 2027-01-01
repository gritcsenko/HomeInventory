using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Events;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.Persistence.Models;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using HomeInventory.Infrastructure.UserManagement.Models.Configurations;
using Microsoft.EntityFrameworkCore;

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
            .New(out var eventVar, userVar, user => new UserCreatedDomainEvent(IdSuppliers.Ulid, DateTime, user))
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
}

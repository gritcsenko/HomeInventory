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
public class OutboxMessageConfigurationTests : BaseTest
{
    private static readonly PolymorphicDomainEventTypeResolver _typeResolver = new([new DomainEventJsonTypeInfo(typeof(UserCreatedDomainEvent)),
    ]);

    public OutboxMessageConfigurationTests() => Fixture.CustomizeId<UserId>();

    [Fact]
    public void UserModel_Should_HavePrimaryKey()
    {
        var sut = CreateSut();
        var builder = new ModelBuilder();

        builder.ApplyConfiguration(sut);

        var model = builder.FinalizeModel();
        var type = model.FindRuntimeEntityType(typeof(OutboxMessage));
        type.Should().NotBeNull();
        var primaryKey = type.FindPrimaryKey();
        primaryKey.Should().NotBeNull();
        primaryKey.Properties.Should().ContainSingle(static x => x.Name == nameof(OutboxMessage.Id));
    }

    [Fact]
    public void UserModel_Should_HaveContentConfigured()
    {
        var sut = CreateSut();
        var builder = new ModelBuilder();

        builder.ApplyConfiguration(sut);

        var model = builder.FinalizeModel();
        var type = model.FindRuntimeEntityType(typeof(OutboxMessage));
        type.Should().NotBeNull();
        var property = type.FindProperty(nameof(OutboxMessage.Content));
        property.Should().NotBeNull();
        var converter = property.GetValueConverter();
        converter.Should().NotBeNull();
        var text = converter.ConvertToProvider(new UserCreatedDomainEvent(IdSuppliers.Ulid.Supply(), DateTime.GetUtcNow(), Fixture.Create<UserId>(), Fixture.Create<Email>()));
        text.Should().NotBeNull();
    }

    [Fact]
    public void Content_Should_NotContainPasswordHash()
    {
        var user = Fixture.Create<User>();
        user.OnUserCreated(IdSuppliers.Ulid, DateTime);
        var domainEvent = user.GetDomainEvents().Single();
        var sut = CreateContentConverter();

        var actual = sut.ConvertToProvider(domainEvent);

        actual.Should().BeOfType<string>()
            .Which.Should().NotContain(user.PasswordHash);
    }

    [Fact]
    public void Content_Should_BeReadBack()
    {
        var expected = new UserCreatedDomainEvent(IdSuppliers.Ulid.Supply(), DateTime.GetUtcNow(), Fixture.Create<UserId>(), Fixture.Create<Email>());
        var sut = CreateContentConverter();
        var stored = sut.ConvertToProvider(expected);

        var actual = sut.ConvertFromProvider(stored);

        actual.Should().Be(expected);
    }

    private static ValueConverter CreateContentConverter()
    {
        var builder = new ModelBuilder();
        builder.ApplyConfiguration(CreateSut());
        return builder.FinalizeModel()
            .FindRuntimeEntityType(typeof(OutboxMessage))!
            .FindProperty(nameof(OutboxMessage.Content))!
            .GetValueConverter()!;
    }

    private static OutboxMessageConfiguration CreateSut() => new(OutboxDatabaseConfigurationApplier.CreateOptions(_typeResolver));
}

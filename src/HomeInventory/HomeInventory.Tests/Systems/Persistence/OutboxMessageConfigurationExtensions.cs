using HomeInventory.Domain.Primitives;
using HomeInventory.Infrastructure.Persistence.Models;
using HomeInventory.Infrastructure.Persistence.Models.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HomeInventory.Tests.Systems.Persistence;

internal static class OutboxMessageConfigurationExtensions
{
    public static ValueConverter<IDomainEvent, string> CreateContentConverter(this OutboxMessageConfiguration configuration)
    {
        var type = new ModelBuilder().Entity<OutboxMessage>();
        configuration.Configure(type);
        return type.Property(static x => x.Content).Metadata.GetValueConverter()
            .Should().BeAssignableTo<ValueConverter<IDomainEvent, string>>().Subject;
    }
}

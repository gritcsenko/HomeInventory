using HomeInventory.Infrastructure.Framework.Models.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeInventory.Infrastructure.StorageManagement.Models.Configurations;

internal sealed class StorageAreaModelConfiguration : IEntityTypeConfiguration<StorageAreaModel>
{
    public void Configure(EntityTypeBuilder<StorageAreaModel> builder)
    {
        builder.HasKey(static x => x.Id);
        builder.Property(static x => x.Id)
            .HasIdConversion();

        builder.Property(static x => x.Name)
            .IsRequired();

        builder.HasMany(static x => x.Products)
            .WithOne()
            .HasForeignKey(ProductAmountModelConfiguration.StorageAreaId)
            .IsRequired();
    }
}

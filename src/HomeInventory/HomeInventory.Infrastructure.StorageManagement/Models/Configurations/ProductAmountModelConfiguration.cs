using HomeInventory.Infrastructure.Framework.Models.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeInventory.Infrastructure.StorageManagement.Models.Configurations;

internal sealed class ProductAmountModelConfiguration : IEntityTypeConfiguration<ProductAmountModel>
{
    public void Configure(EntityTypeBuilder<ProductAmountModel> builder)
    {
        builder.ToTable("Products");

        builder.Property(static x => x.StorageAreaId)
            .HasIdConversion();
        builder.HasKey(static x => new { x.StorageAreaId, x.ProductName });

        builder.Property(static x => x.ProductName)
            .HasColumnName("Product")
            .IsRequired();

        builder.OwnsOne(static x => x.Amount, static amount =>
        {
            amount.Property(static x => x.Value)
                .HasColumnName("Amount")
                .IsRequired();

            amount.Property(static x => x.UnitName)
                .HasColumnName("Unit")
                .IsRequired();
        });
    }
}

using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Framework.Models.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeInventory.Infrastructure.Persistence.Models.Configurations;

internal sealed class ProductAmountModelConfiguration : IEntityTypeConfiguration<ProductAmountModel>
{
    public void Configure(EntityTypeBuilder<ProductAmountModel> builder)
    {
        builder.ToTable("Products");

        builder.Property<ProductId>(nameof(ProductModel.Id))
            .HasIdConversion();
        builder.HasKey(nameof(ProductModel.Id));

        builder.Property(static x => x.Value)
            .HasColumnName("Amount")
            .IsRequired();

        builder.Property(static x => x.UnitName)
            .HasColumnName("Unit")
            .IsRequired();
    }
}

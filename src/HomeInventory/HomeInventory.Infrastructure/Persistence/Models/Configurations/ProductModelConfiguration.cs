using HomeInventory.Infrastructure.Framework.Models.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeInventory.Infrastructure.Persistence.Models.Configurations;

internal sealed class ProductModelConfiguration : IEntityTypeConfiguration<ProductModel>
{
    public void Configure(EntityTypeBuilder<ProductModel> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(static x => x.Id);
        builder.Property(static x => x.Id)
            .HasIdConversion();

        builder.Property(static x => x.Name)
            .IsRequired();

        builder.HasOne(static x => x.Amount)
            .WithOne()
            .HasForeignKey<ProductAmountModel>(nameof(ProductModel.Id));
        builder.Navigation(static x => x.Amount)
            .IsRequired()
            .AutoInclude();
    }
}

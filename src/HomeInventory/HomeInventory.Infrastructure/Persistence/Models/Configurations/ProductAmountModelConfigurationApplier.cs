using HomeInventory.Infrastructure.Framework.Models.Configuration;

namespace HomeInventory.Infrastructure.Persistence.Models.Configurations;

internal sealed class ProductAmountModelConfigurationApplier() : BaseDatabaseConfigurationApplier<ProductAmountModelConfiguration, ProductAmountModel>(static () => new());

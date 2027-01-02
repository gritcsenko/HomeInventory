using HomeInventory.Infrastructure.Framework.Models.Configuration;

namespace HomeInventory.Infrastructure.StorageManagement.Models.Configurations;

internal sealed class ProductAmountModelConfigurationApplier() : BaseDatabaseConfigurationApplier<ProductAmountModelConfiguration, ProductAmountModel>(static () => new());

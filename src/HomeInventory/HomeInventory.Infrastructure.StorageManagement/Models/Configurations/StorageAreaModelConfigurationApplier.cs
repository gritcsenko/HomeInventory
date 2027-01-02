using HomeInventory.Infrastructure.Framework.Models.Configuration;

namespace HomeInventory.Infrastructure.StorageManagement.Models.Configurations;

internal sealed class StorageAreaModelConfigurationApplier() : BaseDatabaseConfigurationApplier<StorageAreaModelConfiguration, StorageAreaModel>(static () => new());

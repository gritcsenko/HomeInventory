using HomeInventory.Infrastructure.Framework.Models.Configuration;

namespace HomeInventory.Infrastructure.Persistence.Models.Configurations;

internal sealed class StorageAreaModelConfigurationApplier() : BaseDatabaseConfigurationApplier<StorageAreaModelConfiguration, StorageAreaModel>(static () => new());

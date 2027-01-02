using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Tests.Domain;
using HomeInventory.Web.StorageManagement;
using Microsoft.Extensions.Configuration;

namespace HomeInventory.Tests.Systems.Modules;

public sealed class AreaModuleTestContext : BaseApiModuleGivenTestContext<AreaModuleTestContext, AreaCarterModule>
{
    public AreaModuleTestContext(BaseTest test)
        : base(test) =>
        Customize<StorageAreaCustomization>();

    public AreaModuleTestContext Request(out IVariable<PutProductRequest> request, IVariable<ProductAmount> product) =>
        New(out request, product, static p => new(p.Product.Name, p.Amount.Value, p.Amount.Unit.Name));

    protected override void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        base.AddServices(services, configuration);
        services
            .AddSingleton<IAmountFactory, AmountFactory>()
            .AddScoped<ContractsMapper>()
            .AddSubstitute<IStorageAreaRepository>()
            .AddSubstitute<IUnitOfWork>();
    }
}

using System.Diagnostics.CodeAnalysis;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Infrastructure.Persistence;
using HomeInventory.Tests.Framework;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HomeInventory.Tests.Acceptance.Drivers;

[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
internal sealed class HomeInventoryApiDriver : ApiFactory<Api.AppBuilder>, IHomeInventoryApiDriver
{
    private static readonly TimeOnly _noon = new(12, 0, 0);

    private readonly ITestingConfiguration _configuration;
    private readonly Lazy<IAreaApiDriver> _lazyArea;
    private readonly Lazy<IAuthenticationApiDriver> _lazyAuthentication;
    private readonly Lazy<IUserManagementApiDriver> _lazyUserManagement;

    public HomeInventoryApiDriver(ITestingConfiguration configuration)
    {
        _configuration = configuration;
        _lazyArea = new(CreateArea, true);
        _lazyAuthentication = new(CreateAuthentication, true);
        _lazyUserManagement = new(CreateUserManagement, true);
    }

    public IAreaApiDriver Area => _lazyArea.Value;

    public IAuthenticationApiDriver Authentication => _lazyAuthentication.Value;

    public IUserManagementApiDriver UserManagement => _lazyUserManagement.Value;

    public void SetToday(DateOnly today) =>
        Services.GetRequiredService<MutableDateTimeService>().SetUtcNow(today.ToDateTime(_noon));

    public async Task AddAreasAsync(IEnumerable<string> names, CancellationToken cancellationToken)
    {
        await using var scope = Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IStorageAreaRepository>();
        foreach (var name in names)
        {
            await repository.AddAsync(new StorageArea(new(IdSuppliers.Ulid.Supply())) { Name = new(name) }, cancellationToken);
        }

        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<ProductAmount>> GetProductsAsync(string areaName, CancellationToken cancellationToken)
    {
        await using var scope = Services.CreateAsyncScope();
        var area = await scope.ServiceProvider.GetRequiredService<IStorageAreaRepository>()
            .GetAllAsync()
            .SingleAsync(a => a.Name.Value == areaName, cancellationToken);
        return area.Products;
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.UseEnvironment(_configuration.EnvironmentName);

        builder.ConfigureServices(services =>
        {
            var id = Ulid.NewUlid();
            services.ReplaceWithSingleton(_ => DbContextFactory.CreateInMemoryOptions<DatabaseContext>("HomeInventory", id));
            services.AddSingleton<MutableDateTimeService>();
            services.ReplaceWithScoped<TimeProvider>(sp => sp.GetRequiredService<MutableDateTimeService>());
        });

        return base.CreateHost(builder);
    }

    private AreaApiDriver CreateArea() => new(CreateClient());

    private AuthenticationApiDriver CreateAuthentication() => new(CreateClient());

    private UserManagementApiDriver CreateUserManagement() => new(CreateClient());

    private sealed class MutableDateTimeService : TimeProvider
    {
        private DateTimeOffset _utcNow = DateTimeOffset.UtcNow;

        public override DateTimeOffset GetUtcNow() => _utcNow;

        public void SetUtcNow(DateTimeOffset value) => _utcNow = value;
    }
}

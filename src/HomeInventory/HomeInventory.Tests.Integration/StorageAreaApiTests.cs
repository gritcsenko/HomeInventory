using System.Diagnostics.CodeAnalysis;
using System.Net;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Contracts.UserManagement;
using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.StorageManagement.Aggregates;
using HomeInventory.Domain.StorageManagement.Persistence;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Tests.Framework.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddAsyncDisposable")]
public sealed class StorageAreaApiTests : BaseTest
{
    private readonly ApiFactory<Api.AppBuilder> _appFactory = new();

    public StorageAreaApiTests()
    {
        Fixture.CustomizeRegisterRequest();
        AddAsyncDisposable(_appFactory);
    }

    [Theory]
    [InlineData(1, "Unknown")]
    [InlineData(1, nameof(AmountUnit.Kelvin))]
    [InlineData(0.5, nameof(AmountUnit.Piece))]
    public async Task PutProduct_ReturnsProblem_WhenAmountIsRefused(decimal amount, string unit)
    {
        using var sut = _appFactory.CreateClient();
        var token = await sut.LogInAsync(Fixture.Create<RegisterRequest>(), Cancellation.Token);
        var areaId = await AddAreaAsync();
        var body = new PutProductRequest(Fixture.Create<string>(), amount, unit);

        using var response = await sut.Request(ApiRoutes.AreaProducts(areaId)).WithOAuthBearerToken(token).AllowAnyHttpStatus().PostJsonAsync(body, Cancellation.Token);

        var problem = await response.GetJsonAsync<ProblemDetails>(Cancellation.Token);
        problem.Title.Should().Be(nameof(ValidationError), problem.Detail);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<Ulid> AddAreaAsync()
    {
        await using var scope = _appFactory.Services.CreateAsyncScope();
        var area = new StorageArea(new(Ulid.NewUlid())) { Name = new(Fixture.Create<string>()) };
        await scope.ServiceProvider.GetRequiredService<IStorageAreaRepository>().AddAsync(area, Cancellation.Token);
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(Cancellation.Token);
        return area.Id.Value;
    }
}

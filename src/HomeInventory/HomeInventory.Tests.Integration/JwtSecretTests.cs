using HomeInventory.Web.UserManagement.Configuration.Validation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Options;

namespace HomeInventory.Tests.Integration;

[IntegrationTest]
public sealed class JwtSecretTests : BaseTest
{
    [Theory]
    [InlineData("")]
    [InlineData(JwtOptionsValidator.PublicSecret)]
    public async Task Api_DoesNotStart_WhenSecretIsMissingOrPublic(string secret)
    {
        await using var sut = await CreateSutAsync(secret);

        var act = () => sut.StartAsync(Cancellation.Token);

        await act.Should().ThrowAsync<OptionsValidationException>().WithMessage("*Secret*");
    }

    private Task<WebApplication> CreateSutAsync(string secret) =>
        new Api.AppBuilder([$"--JwtOptions:Secret={secret}"]).BuildAsync(Cancellation.Token);
}

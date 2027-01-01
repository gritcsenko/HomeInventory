using System.Diagnostics.CodeAnalysis;
using HomeInventory.Contracts;

namespace HomeInventory.Tests.Framework.Http;

[UnitTest]
[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed by BaseTest via AddDisposable")]
public sealed class ApiResponseTests : BaseTest
{
    private readonly HttpResponseMessage _message = new();
    private readonly ApiResponse _sut;

    public ApiResponseTests()
    {
        _sut = new(_message);
        AddDisposable(_sut);
    }

    [Fact]
    public async Task GetJsonAsync_ShouldReturnBody()
    {
        var expected = Fixture.Create<LoginRequest>();
        _message.Content = JsonContent.Create(expected);

        var actual = await _sut.GetJsonAsync<LoginRequest>(Cancellation.Token);

        actual.Should().Be(expected);
    }

    [Fact]
    public async Task GetJsonAsync_ShouldThrow_WhenBodyIsNull()
    {
        _message.Content = new StringContent("null");

        Func<Task> action = () => _sut.GetJsonAsync<LoginRequest>(Cancellation.Token);

        await action.Should().ThrowAsync<InvalidOperationException>().WithMessage("*LoginRequest*");
    }

    [Fact]
    public async Task ReceiveJson_ShouldReturnBody_AndDisposeResponse()
    {
        var expected = Fixture.Create<LoginRequest>();
        _message.Content = JsonContent.Create(expected);

        var actual = await Task.FromResult(_sut).ReceiveJson<LoginRequest>(Cancellation.Token);

        actual.Should().Be(expected);
        Func<Task> action = () => _message.Content.ReadAsStringAsync(Cancellation.Token);
        await action.Should().ThrowAsync<ObjectDisposedException>();
    }

    [Fact]
    public async Task GetStringAsync_ShouldReturnBody()
    {
        var expected = Fixture.Create<string>();
        _message.Content = new StringContent(expected);

        var actual = await _sut.GetStringAsync(Cancellation.Token);

        actual.Should().Be(expected);
    }

    [Fact]
    public async Task GetBytesAsync_ShouldReturnBody()
    {
        var expected = Fixture.Create<byte[]>();
        _message.Content = new ByteArrayContent(expected);

        var actual = await _sut.GetBytesAsync(Cancellation.Token);

        actual.Should().Equal(expected);
    }

    [Fact]
    public async Task GetStreamAsync_ShouldReturnBody()
    {
        var expected = Fixture.Create<string>();
        _message.Content = new StringContent(expected);

        await using var actual = await _sut.GetStreamAsync(Cancellation.Token);

        using var reader = new StreamReader(actual);
        (await reader.ReadToEndAsync(Cancellation.Token)).Should().Be(expected);
    }
}

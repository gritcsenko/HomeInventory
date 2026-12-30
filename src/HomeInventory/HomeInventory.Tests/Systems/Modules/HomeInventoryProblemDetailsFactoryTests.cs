using System.Diagnostics;
using System.Text.Json;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Web.ErrorHandling;
using Meziantou.Framework.SnapshotTesting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;

namespace HomeInventory.Tests.Systems.Modules;

[UnitTest]
public class HomeInventoryProblemDetailsFactoryTests : BaseTest
{
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Converters = { new DataContractJsonConverter<Error>() },
    };

    private readonly ApiBehaviorOptions _options;
    private readonly HttpContext _context = new DefaultHttpContext();
    private readonly string _title;
    private readonly string _type;
    private readonly string _detail;
    private readonly string _instance;
    private readonly ModelStateDictionary _state;
    private readonly ErrorMapping _mapping = ErrorMappingBuilder.CreateDefault().Build();

    public HomeInventoryProblemDetailsFactoryTests()
    {
        AutoFaker.CustomizeApiBehaviorOptions();
        _options = AutoFaker.Generate<ApiBehaviorOptions>();
        _title = AutoFaker.Generate<string>();
        _type = AutoFaker.Generate<string>();
        _detail = AutoFaker.Generate<string>();
        _instance = AutoFaker.Generate<string>();
        _state = new();
    }

    [Fact]
    public void CreateProblemDetails_Should_SetDefaultStatusTo500()
    {
        var sut = CreateSut();

        var details = sut.CreateProblemDetails(_context, statusCode: null);

        details.Should().NotBeNull();
        details.Status.Should().Be(StatusCodes.Status500InternalServerError);
    }

    [Fact]
    public void CreateProblemDetails_Should_PassValues()
    {
        var sut = CreateSut();
        var statusCode = StatusCodes.Status501NotImplemented;

        var details = sut.CreateProblemDetails(_context, statusCode, _title, _type, _detail, _instance);

        using var scope = new AssertionScope();
        details.Status.Should().Be(statusCode);
        details.Title.Should().Be(_title);
        details.Type.Should().Be(_type);
        details.Detail.Should().Be(_detail);
        details.Instance.Should().Be(_instance);
    }

    [Fact]
    public void CreateProblemDetails_Should_SetDefaultsForStatusCode()
    {
        var sut = CreateSut();
        var statusCode = StatusCodes.Status501NotImplemented;
        _options.ClientErrorMapping[statusCode] = new() { Title = _title, Link = _type };

        var details = sut.CreateProblemDetails(_context, statusCode, title: null, type: null);

        using var scope = new AssertionScope();
        details.Status.Should().Be(statusCode);
        details.Title.Should().Be(_title);
        details.Type.Should().Be(_type);
    }

    [Fact]
    public void CreateProblemDetails_Should_SetTraceIdentifierFromCurrentActivity()
    {
        var sut = CreateSut();
        using var activity = new Activity("Testing");
        activity.Start();
        var id = activity.Id;

        var details = sut.CreateProblemDetails(_context);
        activity.Stop();

        using var scope = new AssertionScope();
        details.Extensions.Should().ContainKey("traceId")
            .WhoseValue.Should().BeOfType<string>()
            .Which.Should().Be(id);
    }

    [Fact]
    public void CreateProblemDetails_Should_SetTraceIdentifierFromContextWhenNoCurrentActivity()
    {
        var sut = CreateSut();
        var id = AutoFaker.Generate<string>();
        _context.TraceIdentifier = id;

        var details = sut.CreateProblemDetails(_context);

        using var scope = new AssertionScope();
        Activity.Current.Should().BeNull();
        details.Extensions.Should().ContainKey("traceId")
            .WhoseValue.Should().BeOfType<string>()
            .Which.Should().Be(id);
    }

    [Fact]
    public void ConvertToProblem_Should_ThrowInvalidOperationException_When_NoErrors()
    {
        var sut = CreateSut();

        Action action = () => sut.ConvertToProblem([]);

        action.Should().ThrowExactly<InvalidOperationException>();
    }

    [Fact]
    public void ConvertToProblem_Should_Convert_When_SingleError()
    {
        var sut = CreateSut();
        var expectedDetail = AutoFaker.Generate<string>();
        var error = new ValidationError(expectedDetail, AutoFaker.Generate<object>());
        var metadata = new Dictionary<string, object?>
        {
            ["errorCodes"] = new[] { error.GetType().Name },
            ["errors"] = new Error[] { error },
        };
        var errorType = error.GetType();
        var expectedStatus = (int)_mapping.GetError(errorType);
        var expectedTitle = errorType.Name;

        var details = sut.ConvertToProblem([error]);

        using var scope = new AssertionScope();
        details.Status.Should().Be(expectedStatus);
        details.Title.Should().Be(expectedTitle);
        details.Type.Should().BeNull();
        details.Detail.Should().Be(expectedDetail);
        details.Instance.Should().BeNull();
        foreach (var (key, value) in metadata)
        {
            details.Extensions.Should().ContainKey(key)
                .WhoseValue.Should().BeEquivalentTo(value);
        }
    }

    [Fact]
    public void ConvertToProblem_Should_Convert_When_MultipleDifferentErrors()
    {
        var sut = CreateSut();
        var messages = AutoFaker.Generate<string>(2).ToArray();
        var metadata = AutoFaker.Generate<Dictionary<string, object>>();
        var errors = new Error[] { new ValidationError(messages[0], metadata), new ConflictError(messages[1]) };
        var expectedStatus = (int)_mapping.GetDefaultError();

        var details = sut.ConvertToProblem(errors);

        details.Should().NotBeNull();
        details.Status.Should().Be(expectedStatus);
        details.Title.Should().Be("Multiple Problems");
        details.Type.Should().BeNull();
        details.Detail.Should().Be("There were multiple problems that have occurred.");
        details.Instance.Should().BeNull();
        details.Extensions.Should().ContainKey("problems")
            .WhoseValue.Should().BeAssignableTo<ProblemDetails[]>()
            .Which.Should().HaveSameCount(errors);
    }

    [Fact]
    public void ConvertToProblem_Should_MatchSnapshot()
    {
        var sut = CreateSut();
        var errors = new Error[] { new ValidationError("Email is invalid", "user@"), new ConflictError("Email is taken") };

        var details = sut.ConvertToProblem(errors, "trace-id");

        Snapshot.Validate(JsonSerializer.Serialize(details, _jsonOptions), "json");
    }

    [Fact]
    public void ConvertToProblem_Should_ConvertWithCorrectStatus_When_MultipleSimilarErrors()
    {
        var sut = CreateSut();
        var messages = AutoFaker.Generate<string>(2).ToArray();
        var metadata = AutoFaker.Generate<Dictionary<string, object>>();
        var errors = new Error[] { new ValidationError(messages[0], metadata), new ValidationError(messages[1], null!) };
        var expectedStatus = (int)_mapping.GetError(errors[0].GetType());

        var details = sut.ConvertToProblem(errors);

        details.Status.Should().Be(expectedStatus);
    }

    [Fact]
    public void CreateValidationProblemDetails_Should_SetDefaultStatusTo400()
    {
        var sut = CreateSut();

        var details = sut.CreateValidationProblemDetails(_context, _state, statusCode: null);

        details.Should().NotBeNull();
        details.Status.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public void CreateValidationProblemDetails_Should_PassValues()
    {
        var sut = CreateSut();
        var state = new ModelStateDictionary();
        var key = AutoFaker.Generate<string>();
        var errorMessage = AutoFaker.Generate<string>();
        state.AddModelError(key, errorMessage);
        var statusCode = StatusCodes.Status402PaymentRequired;

        var details = sut.CreateValidationProblemDetails(_context, state, statusCode, _title, _type, _detail, _instance);

        details.Should().NotBeNull();
        details.Status.Should().Be(statusCode);
        details.Title.Should().Be(_title);
        details.Type.Should().Be(_type);
        details.Detail.Should().Be(_detail);
        details.Instance.Should().Be(_instance);
        details.Errors.Should().ContainKey(key)
            .WhoseValue.Should().BeEquivalentTo(errorMessage);
    }

    [Fact]
    public void CreateValidationProblemDetails_Should_SetDefaultsForStatusCode()
    {
        var sut = CreateSut();
        var statusCode = StatusCodes.Status402PaymentRequired;
        var title = new HttpValidationProblemDetails().Title;
        _options.ClientErrorMapping[statusCode] = new() { Title = AutoFaker.Generate<string>(), Link = _type };

        var details = sut.CreateValidationProblemDetails(_context, _state, statusCode, title: null, type: null);

        details.Should().NotBeNull();
        details.Status.Should().Be(statusCode);
        details.Title.Should().Be(title);
        details.Type.Should().Be(_type);
    }

    [Fact]
    public void CreateValidationProblemDetails_Should_SetTraceIdentifierFromCurrentActivity()
    {
        var sut = CreateSut();
        using var activity = new Activity("Testing");
        activity.Start();
        var id = activity.Id;

        var details = sut.CreateValidationProblemDetails(_context, _state);
        activity.Stop();

        details.Should().NotBeNull();
        details.Extensions.Should().ContainKey("traceId")
            .WhoseValue.Should().BeOfType<string>()
            .Which.Should().Be(id);
    }

    [Fact]
    public void CreateValidationProblemDetails_Should_SetTraceIdentifierFromContextWhenNoCurrentActivity()
    {
        var sut = CreateSut();
        var id = AutoFaker.Generate<string>();
        _context.TraceIdentifier = id;

        var details = sut.CreateValidationProblemDetails(_context, _state);

        Activity.Current.Should().BeNull();
        details.Should().NotBeNull();
        details.Extensions.Should().ContainKey("traceId")
            .WhoseValue.Should().BeOfType<string>()
            .Which.Should().Be(id);
    }

    private HomeInventoryProblemDetailsFactory CreateSut() => new(_mapping, Options.Create(_options));
}

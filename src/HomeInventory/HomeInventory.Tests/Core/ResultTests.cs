namespace HomeInventory.Tests.Core;

[UnitTest]
public sealed class ResultTests
{
    private static readonly Guid _value = Guid.NewGuid();
    private static readonly Guid _other = Guid.NewGuid();
    private static readonly Error _error = TestDummyError.Fail;
    private readonly Result<Guid> _success = _value;
    private readonly Result<Guid> _fail = _error;

    [Fact]
    public void IsSuccess_ShouldBeTrue_WhenSuccess()
    {
        using var scope = new AssertionScope();
        _success.IsSuccess.Should().BeTrue();
        _success.IsFail.Should().BeFalse();
    }

    [Fact]
    public void IsFail_ShouldBeTrue_WhenFail()
    {
        using var scope = new AssertionScope();
        _fail.IsFail.Should().BeTrue();
        _fail.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void IsSuccess_ShouldReturnValue_WhenSuccess()
    {
        var actual = _success.IsSuccess(out var success, out var error);

        using var scope = new AssertionScope();
        actual.Should().BeTrue();
        success.Should().Be(_value);
        error.Should().BeNull();
    }

    [Fact]
    public void IsSuccess_ShouldReturnError_WhenFail()
    {
        var actual = _fail.IsSuccess(out var success, out var error);

        using var scope = new AssertionScope();
        actual.Should().BeFalse();
        success.Should().Be(Guid.Empty);
        error.Should().BeSameAs(_error);
    }

    [Fact]
    public void IsSuccess_ShouldThrow_WhenDefault()
    {
        Result<Guid> sut = default;

        Action action = () => _ = sut.IsSuccess(out _, out _);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void IsSuccess_ShouldReturnTrue_WhenSuccessWithoutValue()
    {
        Result<None> sut = None.Default;

        var actual = sut.IsSuccess(out var error);

        using var scope = new AssertionScope();
        actual.Should().BeTrue();
        error.Should().BeNull();
    }

    [Fact]
    public void IsSuccess_ShouldReturnError_WhenFailWithoutValue()
    {
        Result<None> sut = _error;

        var actual = sut.IsSuccess(out var error);

        using var scope = new AssertionScope();
        actual.Should().BeFalse();
        error.Should().BeSameAs(_error);
    }

    [Fact]
    public void IsFailure_ShouldReturnFalse_WhenSuccessWithoutValue()
    {
        Result<None> sut = None.Default;

        var actual = sut.IsFailure(out var error);

        using var scope = new AssertionScope();
        actual.Should().BeFalse();
        error.Should().BeNull();
    }

    [Fact]
    public void IsFailure_ShouldReturnError_WhenFailWithoutValue()
    {
        Result<None> sut = _error;

        var actual = sut.IsFailure(out var error);

        using var scope = new AssertionScope();
        actual.Should().BeTrue();
        error.Should().BeSameAs(_error);
    }

    [Fact]
    public void IsSuccess_ShouldThrow_WhenDefaultWithoutValue()
    {
        Result<None> sut = default;

        Action action = () => _ = sut.IsSuccess(out _);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void IsFailure_ShouldThrow_WhenDefaultWithoutValue()
    {
        Result<None> sut = default;

        Action action = () => _ = sut.IsFailure(out _);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenSameSuccess()
    {
        Result<Guid> same = _value;

        using var scope = new AssertionScope();
        _success.Equals(same).Should().BeTrue();
        _success.Equals((object)same).Should().BeTrue();
        (_success == same).Should().BeTrue();
        (_success != same).Should().BeFalse();
        _success.GetHashCode().Should().Be(same.GetHashCode());
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenSameError()
    {
        Result<Guid> same = _error;

        using var scope = new AssertionScope();
        _fail.Equals(same).Should().BeTrue();
        (_fail == same).Should().BeTrue();
        (_fail != same).Should().BeFalse();
        _fail.GetHashCode().Should().Be(same.GetHashCode());
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenDifferentSuccess()
    {
        Result<Guid> different = _other;

        using var scope = new AssertionScope();
        _success.Equals(different).Should().BeFalse();
        _success.Equals((object)different).Should().BeFalse();
        (_success == different).Should().BeFalse();
        (_success != different).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenComparedSuccessWithFail()
    {
        using var scope = new AssertionScope();
        _success.Equals(_fail).Should().BeFalse();
        _fail.Equals(_success).Should().BeFalse();
        (_success == _fail).Should().BeFalse();
        (_success != _fail).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenObjectIsNotValidated()
    {
        using var scope = new AssertionScope();
        _success.Equals(new object()).Should().BeFalse();
        _success.Equals((object?)null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_ShouldReturnZero_WhenDefault()
    {
        Result<Guid> sut = default;

        sut.GetHashCode().Should().Be(0);
    }

    [Fact]
    public void OperatorTrue_ShouldBeTrue_WhenSuccess()
    {
        var actual = _success ? _value : _other;

        actual.Should().Be(_value);
    }

    [Fact]
    public void OperatorTrue_ShouldBeFalse_WhenFail()
    {
        var actual = _fail ? _value : _other;

        actual.Should().Be(_other);
    }

    [Fact]
    public void And_ShouldReturnSecond_WhenBothAreSuccess()
    {
        Result<Guid> second = _other;

        var actual = _success && second;

        actual.Should().BeSuccess().Which.Should().Be(_other);
    }

    [Fact]
    public void And_ShouldReturnError_WhenFirstIsFail()
    {
        var actual = _fail & _success;

        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
    }

    [Fact]
    public void And_ShouldThrow_WhenFirstIsDefault()
    {
        Result<Guid> sut = default;

        Action action = () => _ = sut && _success;

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void And_ShouldNotEvaluateSecond_WhenFirstIsFail()
    {
        var evaluated = false;
        Result<Guid> GetSecond()
        {
            evaluated = true;
            return _success;
        }

        var actual = _fail && GetSecond();

        using var scope = new AssertionScope();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
        evaluated.Should().BeFalse();
    }

    [Fact]
    public void And_ShouldReturnError_WhenSecondIsFail()
    {
        var actual = _success && _fail;

        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
    }

    [Fact]
    public void Select_ShouldProject_WhenSuccess()
    {
        var actual = _success.Select(static x => x.ToString());

        actual.Should().BeSuccess().Which.Should().Be(_value.ToString());
    }

    [Fact]
    public void Select_ShouldKeepError_WhenFail()
    {
        var invoked = false;

        var actual = _fail.Select(x =>
        {
            invoked = true;
            return x.ToString();
        });

        using var scope = new AssertionScope();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
        invoked.Should().BeFalse();
    }

    [Fact]
    public void Match_ShouldUseOnSuccess_WhenSuccess()
    {
        var actual = _success.Match(static x => x.ToString(), static e => e.Message);

        actual.Should().Be(_value.ToString());
    }

    [Fact]
    public void Match_ShouldUseOnError_WhenFail()
    {
        var actual = _fail.Match(static x => x.ToString(), static e => e.Message);

        actual.Should().Be(_error.Message);
    }

    [Fact]
    public void ThrowIfFailed_ShouldReturnValue_WhenSuccess()
    {
        var actual = _success.ThrowIfFailed(static _ => new InvalidOperationException());

        actual.Should().Be(_value);
    }

    [Fact]
    public void ThrowIfFailed_ShouldThrow_WhenFail()
    {
        var expected = new InvalidOperationException();
        Error? captured = null;

        Action action = () => _fail.ThrowIfFailed(e =>
        {
            captured = e;
            return expected;
        });

        using var scope = new AssertionScope();
        action.Should().Throw<InvalidOperationException>().Which.Should().BeSameAs(expected);
        captured.Should().BeSameAs(_error);
    }

    [Fact]
    public void ThrowIfFailed_ShouldReturnValue_WhenSuccessAndNoFactory()
    {
        var actual = _success.ThrowIfFailed();

        actual.Should().Be(_value);
    }

    [Fact]
    public void ThrowIfFailed_ShouldThrowExceptionOfError_WhenFailAndNoFactory()
    {
        Action action = () => _fail.ThrowIfFailed();

        action.Should().Throw<ErrorException>().Which.Error.Should().BeSameAs(_error);
    }

    [Fact]
    public void ThrowIfSuccess_ShouldReturnError_WhenFail()
    {
        var actual = _fail.ThrowIfSuccess(static _ => new InvalidOperationException());

        actual.Should().BeSameAs(_error);
    }

    [Fact]
    public void ThrowIfSuccess_ShouldThrow_WhenSuccess()
    {
        var expected = new InvalidOperationException();
        Guid? captured = null;

        Action action = () => _success.ThrowIfSuccess(x =>
        {
            captured = x;
            return expected;
        });

        using var scope = new AssertionScope();
        action.Should().Throw<InvalidOperationException>().Which.Should().BeSameAs(expected);
        captured.Should().Be(_value);
    }

    [Fact]
    public void IfSuccess_ShouldInvokeActionAndReturnSame_WhenSuccess()
    {
        Guid? captured = null;

        var actual = _success.IfSuccess(x => captured = x);

        using var scope = new AssertionScope();
        captured.Should().Be(_value);
        actual.Should().BeSuccess().Which.Should().Be(_value);
    }

    [Fact]
    public void IfSuccess_ShouldNotInvokeAction_WhenFail()
    {
        var invoked = false;

        var actual = _fail.IfSuccess(_ => invoked = true);

        using var scope = new AssertionScope();
        invoked.Should().BeFalse();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
    }

    [Fact]
    public async Task IfSuccessAsync_ShouldInvokeActionAndReturnSame_WhenSuccess()
    {
        Guid? captured = null;

        var actual = await _success.IfSuccessAsync(x =>
        {
            captured = x;
            return Task.CompletedTask;
        });

        using var scope = new AssertionScope();
        captured.Should().Be(_value);
        actual.Should().BeSuccess().Which.Should().Be(_value);
    }

    [Fact]
    public async Task IfSuccessAsync_ShouldNotInvokeAction_WhenFail()
    {
        var invoked = false;

        var actual = await _fail.IfSuccessAsync(_ =>
        {
            invoked = true;
            return Task.CompletedTask;
        });

        using var scope = new AssertionScope();
        invoked.Should().BeFalse();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
    }

    [Fact]
    public void SuccessOrNone_ShouldReturnValue_WhenSuccess()
    {
        var actual = _success.SuccessOrNone();

        actual.Should().Be(_value);
    }

    [Fact]
    public void SuccessOrNone_ShouldReturnNone_WhenFail()
    {
        var actual = _fail.SuccessOrNone();

        actual.Should().BeNone();
    }

    [Fact]
    public void FailureOrNone_ShouldReturnError_WhenFail()
    {
        var actual = _fail.FailureOrNone();

        actual.Should().BeSome().Which.Should().BeSameAs(_error);
    }

    [Fact]
    public void FailureOrNone_ShouldReturnNone_WhenSuccess()
    {
        var actual = _success.FailureOrNone();

        actual.Should().BeNone();
    }

    [Fact]
    public async Task SelectAsync_ShouldProject_WhenSuccess()
    {
        var actual = await _success.SelectAsync(static x => Task.FromResult(x.ToString()));

        actual.Should().BeSuccess().Which.Should().Be(_value.ToString());
    }

    [Fact]
    public async Task SelectAsync_ShouldKeepError_WhenFail()
    {
        var invoked = false;

        var actual = await _fail.SelectAsync(x =>
        {
            invoked = true;
            return Task.FromResult(x.ToString());
        });

        using var scope = new AssertionScope();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
        invoked.Should().BeFalse();
    }

    [Fact]
    public void SelectMany_ShouldReturnInner_WhenSuccess()
    {
        var actual = _success.SelectMany(static x => (Result<string>)x.ToString());

        actual.Should().BeSuccess().Which.Should().Be(_value.ToString());
    }

    [Fact]
    public void SelectMany_ShouldReturnInnerError_WhenInnerIsFail()
    {
        var actual = _success.SelectMany(static _ => (Result<string>)_error);

        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
    }

    [Fact]
    public void SelectMany_ShouldKeepError_WhenFail()
    {
        var invoked = false;

        var actual = _fail.SelectMany(x =>
        {
            invoked = true;
            return (Result<string>)x.ToString();
        });

        using var scope = new AssertionScope();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
        invoked.Should().BeFalse();
    }

    [Fact]
    public async Task SelectManyAsync_ShouldReturnInner_WhenSuccess()
    {
        var actual = await _success.SelectManyAsync(static x => Task.FromResult((Result<string>)x.ToString()));

        actual.Should().BeSuccess().Which.Should().Be(_value.ToString());
    }

    [Fact]
    public async Task SelectManyAsync_ShouldReturnInnerError_WhenSelectorFails()
    {
        var actual = await _success.SelectManyAsync(static _ => Task.FromResult((Result<string>)_error));

        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
    }

    [Fact]
    public async Task SelectManyAsync_ShouldKeepError_WhenFail()
    {
        var invoked = false;

        var actual = await _fail.SelectManyAsync(x =>
        {
            invoked = true;
            return Task.FromResult((Result<string>)x.ToString());
        });

        using var scope = new AssertionScope();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
        invoked.Should().BeFalse();
    }

    [Fact]
    public async Task SelectManyAsync_ShouldReturnInner_WhenTaskOfSuccess()
    {
        var actual = await Task.FromResult(_success).SelectManyAsync(static x => (Result<string>)x.ToString());

        actual.Should().BeSuccess().Which.Should().Be(_value.ToString());
    }

    [Fact]
    public async Task SelectManyAsync_ShouldReturnInnerError_WhenInnerIsFail()
    {
        var actual = await Task.FromResult(_success).SelectManyAsync(static _ => (Result<string>)_error);

        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
    }

    [Fact]
    public async Task SelectManyAsync_ShouldKeepError_WhenTaskOfFail()
    {
        var invoked = false;

        var actual = await Task.FromResult(_fail).SelectManyAsync(x =>
        {
            invoked = true;
            return (Result<string>)x.ToString();
        });

        using var scope = new AssertionScope();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
        invoked.Should().BeFalse();
    }

    [Fact]
    public async Task SelectAsync_ShouldProject_WhenTaskOfSuccess()
    {
        var actual = await Task.FromResult(_success).SelectAsync(static x => Task.FromResult(x.ToString()));

        actual.Should().BeSuccess().Which.Should().Be(_value.ToString());
    }

    [Fact]
    public async Task SelectAsync_ShouldKeepError_WhenTaskOfFail()
    {
        var invoked = false;

        var actual = await Task.FromResult(_fail).SelectAsync(x =>
        {
            invoked = true;
            return Task.FromResult(x.ToString());
        });

        using var scope = new AssertionScope();
        actual.Should().BeFailure().Which.Should().BeSameAs(_error);
        invoked.Should().BeFalse();
    }

    [Fact]
    public async Task MatchAsync_ShouldUseOnSuccess_WhenSuccess()
    {
        var actual = await _success.MatchAsync(static x => Task.FromResult(x.ToString()), static e => e.Message);

        actual.Should().Be(_value.ToString());
    }

    [Fact]
    public async Task MatchAsync_ShouldUseOnError_WhenFail()
    {
        var actual = await _fail.MatchAsync(static x => Task.FromResult(x.ToString()), static e => e.Message);

        actual.Should().Be(_error.Message);
    }
}

using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.UserManagement.Models;
using HomeInventory.Infrastructure.UserManagement.Specifications;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class UserHasEmailSpecificationTests : BaseTest
{
    private readonly SpecificationEvaluator _evaluator = SpecificationEvaluator.Default;

    public UserHasEmailSpecificationTests() => AutoFaker.CustomizeId<UserId>();

    [Fact]
    public void Should_SatisfyWithCorrectEmail()
    {
        var email = AutoFaker.Generate<string>();
        var user = AutoFaker.For<UserModel>()
            .RuleFor(static x => x.Email, email)
            .Generate();
        var query = new[] { user }.AsQueryable();
        var sut = new UserHasEmailSpecification(new(email));

        var actual = _evaluator.GetQuery(query, sut).Any();

        actual.Should().BeTrue();
    }

    [Fact]
    public void Should_NotSatisfyWithWrongEmail()
    {
        var query = AutoFaker.For<UserModel>()
            .RuleFor(static x => x.Email, AutoFaker.Generate<string>())
            .Generate(3)
            .AsQueryable();
        var sut = new UserHasEmailSpecification(new(AutoFaker.Generate<string>()));

        var actual = _evaluator.GetQuery(query, sut).Any();

        actual.Should().BeFalse();
    }
}

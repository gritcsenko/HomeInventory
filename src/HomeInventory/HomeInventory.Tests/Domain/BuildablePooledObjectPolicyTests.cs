using HomeInventory.Domain.Primitives;
using HomeInventory.Domain.Primitives.Errors;
using HomeInventory.Domain.Primitives.Pools;

namespace HomeInventory.Tests.Domain;

[UnitTest]
public class BuildablePooledObjectPolicyTests : BaseTest
{
    [Fact]
    public void Create_ShouldReturnBuiltObject()
    {
        var expected = Fixture.Create<Guid>();
        var sut = new TestPolicy(builder => builder.WithValue(expected));

        var actual = sut.Create();

        actual.Value.Should().Be(expected);
    }

    [Fact]
    public void Create_ShouldUseNewBuilder_ForEachObject()
    {
        var builders = new List<TestBuilder>();
        var sut = new TestPolicy(builder => builders.Add(builder.WithValue(Fixture.Create<Guid>())));

        _ = sut.Create();
        _ = sut.Create();

        builders.Should().HaveCount(2).And.OnlyHaveUniqueItems();
    }

    [Fact]
    public void Create_ShouldThrow_WhenBuildFails()
    {
        var sut = new TestPolicy(Functional.None);

        var act = sut.Create;

        act.Should().Throw<ErrorException>().Which.Error.Should().BeOfType<ValueNotSpecifiedError>();
    }

    private sealed class TestPolicy(Action<TestBuilder> onCreate) : BuildablePooledObjectPolicy<TestObject, TestBuilder>
    {
        private readonly Action<TestBuilder> _onCreate = onCreate;

        public override bool Return(TestObject obj) => true;

        protected override void OnObjectCreate(TestBuilder builder) => _onCreate(builder);
    }

    private sealed record TestObject(Guid Value) : IValueObject<TestObject>, IBuildableObject<TestObject, TestBuilder>
    {
        public static TestBuilder CreateBuilder() => new();
    }

    private sealed class TestBuilder : ValueObjectBuilder<TestBuilder, TestObject, Guid>
    {
        protected override TestObject ToObject(Guid value) => new(value);
    }
}

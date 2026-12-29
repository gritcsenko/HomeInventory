using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Framework.Specifications;
using HomeInventory.Infrastructure.UserManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Tests.Systems.Persistence;

[UnitTest]
public class RepositoryTests : BaseRepositoryTest
{
    public RepositoryTests() => Fixture.CustomizeId<UserId>();

    [Fact]
    public async Task AddAsync_ShouldAdd()
    {
        var entity = Fixture.Create<User>();
        var sut = CreateSut();

        await sut.AddAsync(entity, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await Context.Set<UserModel>().ToArrayAsync(Cancellation.Token);
        actual.Should().ContainSingle();
    }

    [Fact]
    public async Task AddRangeAsync_ShouldAdd()
    {
        var entities = Fixture.CreateMany<User>().ToArray();
        var sut = CreateSut();

        await sut.AddRangeAsync(entities, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await Context.Set<UserModel>().ToArrayAsync(Cancellation.Token);
        actual.Should().HaveSameCount(entities);
    }

    [Fact]
    public async Task UpdateAsync_ShouldChangeExisting()
    {
        var entity = Fixture.Create<User>();
        var updated = CreateUpdated(entity);
        var sut = CreateSut();
        await sut.AddAsync(entity, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        await sut.UpdateAsync(updated, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await Context.Set<UserModel>().ToArrayAsync(Cancellation.Token);
        actual.Should().ContainSingle().Which.PasswordHash.Should().Be(updated.PasswordHash);
    }

    [Fact]
    public async Task UpdateRangeAsync_ShouldChangeExisting()
    {
        var entities = Fixture.CreateMany<User>().ToArray();
        var updated = entities.Select(CreateUpdated).ToArray();
        var sut = CreateSut();
        await sut.AddRangeAsync(entities, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        await sut.UpdateRangeAsync(updated, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await Context.Set<UserModel>().ToArrayAsync(Cancellation.Token);
        actual.Select(static x => x.PasswordHash).Should().BeEquivalentTo(updated.Select(static x => x.PasswordHash));
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveExisting()
    {
        var entity = Fixture.Create<User>();
        var sut = CreateSut();
        await sut.AddAsync(entity, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        await sut.DeleteAsync(entity, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await Context.Set<UserModel>().ToArrayAsync(Cancellation.Token);
        actual.Should().BeEmpty();
    }

    [Fact]
    public async Task DeleteRangeAsync_ShouldRemoveExisting()
    {
        var entities = Fixture.CreateMany<User>().ToArray();
        var sut = CreateSut();
        await sut.AddRangeAsync(entities, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        await sut.DeleteRangeAsync(entities, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await Context.Set<UserModel>().ToArrayAsync(Cancellation.Token);
        actual.Should().BeEmpty();
    }

    [Fact]
    public async Task FindFirstOptionalAsync_ShouldFindExisting()
    {
        var entity = Fixture.Create<User>();
        var sut = CreateSut();
        await sut.AddAsync(entity, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await sut.FindFirstOptionAsync(new ByIdFilterSpecification<UserModel, UserId>(entity.Id), Cancellation.Token);

        actual.Should().BeSome();
    }

    [Fact]
    public async Task FindFirstOptionalAsync_ShouldNotFindNonExisting()
    {
        var id = Fixture.Create<UserId>();
        var sut = CreateSut();

        var actual = await sut.FindFirstOptionAsync(new ByIdFilterSpecification<UserModel, UserId>(id), Cancellation.Token);

        actual.Should().BeNone();
    }

    [Fact]
    public async Task HasAsync_ShouldFindExisting()
    {
        var entity = Fixture.Create<User>();
        var sut = CreateSut();
        await sut.AddAsync(entity, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await sut.HasAsync(new ByIdFilterSpecification<UserModel, UserId>(entity.Id), Cancellation.Token);

        actual.Should().BeTrue();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnExpected()
    {
        var model = Fixture.Create<UserModel>();
        var sut = CreateSut();
        await Context.Set<UserModel>().AddAsync(model, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await sut.GetAllAsync(Cancellation.Token).ToArrayAsync(Cancellation.Token);

        actual.Should().ContainSingle();
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnFalse_WhenNoModels()
    {
        var sut = CreateSut();

        var actual = await sut.AnyAsync(Cancellation.Token);

        actual.Should().BeFalse();
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnTrue_WhenModelsStored()
    {
        var model = Fixture.Create<UserModel>();
        var sut = CreateSut();
        await Context.Set<UserModel>().AddAsync(model, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await sut.AnyAsync(Cancellation.Token);

        actual.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task CountAsync_ShouldReturnCorrectCount(int expectedCount)
    {
        var models = Fixture.CreateMany<UserModel>(expectedCount);
        var sut = CreateSut();
        await Context.Set<UserModel>().AddRangeAsync(models, Cancellation.Token);
        await Context.SaveChangesAsync(Cancellation.Token);

        var actual = await sut.CountAsync(Cancellation.Token);

        actual.Should().Be(expectedCount);
    }

    private User CreateUpdated(User entity) =>
        new(entity.Id)
        {
            Email = entity.Email,
            PasswordHash = Fixture.Create<string>(),
        };

    private FakeRepository CreateSut() => new(Context, PersistenceService, TimeProvider);

    private class FakeRepository(IDatabaseContext context, IEventsPersistenceService persistenceService, TimeProvider timeProvider) : Repository<UserModel, User, UserId>(context, SpecificationEvaluator.Default, persistenceService, new UserMapper(timeProvider))
    {
    }
}

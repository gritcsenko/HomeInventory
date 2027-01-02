using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using HomeInventory.Domain.UserManagement.Aggregates;
using HomeInventory.Domain.UserManagement.Persistence;
using HomeInventory.Domain.UserManagement.ValueObjects;
using HomeInventory.Infrastructure.Framework;
using HomeInventory.Infrastructure.Framework.Specifications;
using HomeInventory.Infrastructure.UserManagement.Models;
using HomeInventory.Infrastructure.UserManagement.Specifications;
using Microsoft.EntityFrameworkCore;

namespace HomeInventory.Infrastructure.UserManagement;

internal sealed class UserRepository(IDatabaseContext context, ISpecificationEvaluator evaluator, IEventsPersistenceService eventsPersistenceService, UserMapper mapper) : IUserRepository
{
    private readonly IDatabaseContext _context = context;
    private readonly ISpecificationEvaluator _evaluator = evaluator;
    private readonly IEventsPersistenceService _eventsPersistenceService = eventsPersistenceService;
    private readonly UserMapper _mapper = mapper;

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        _context.GetDbSet<UserModel>().Add(ToModel(user));
        await _eventsPersistenceService.SaveEventsAsync(user, cancellationToken);
    }

    public async Task<bool> IsUserHasEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        await Query(new UserHasEmailSpecification(email)).AnyAsync(cancellationToken);

    public async Task<Optional<User>> FindFirstByEmailUserOptionalAsync(Email email, CancellationToken cancellationToken = default)
    {
        var user = await _mapper.FromPersistent(Query(new UserHasEmailSpecification(email))).FirstOrDefaultAsync(cancellationToken);
        return user.NoneIfNull();
    }

    public async Task<bool> HasPermissionAsync(UserId userId, string permission, CancellationToken cancellationToken = default) =>
        await Query(new ByIdFilterSpecification<UserModel, UserId>(userId)).AnyAsync(cancellationToken);

    private IQueryable<UserModel> Query(ISpecification<UserModel> specification) =>
        _context.GetDbSet<UserModel>().WithSpecification(specification, _evaluator);

    private UserModel ToModel(User user) =>
        _context.FindTracked<UserModel>(m => m.Id.Equals(user.Id))
            .Match(
                onSome: existing => _context.SetValues(existing, _mapper.ToPersistent(user, existing)),
                onNone: () => _mapper.ToPersistent(user));
}

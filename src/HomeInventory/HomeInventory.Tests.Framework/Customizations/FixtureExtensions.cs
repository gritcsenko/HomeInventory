using Bogus;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.ValueObjects;

namespace HomeInventory.Tests.Framework.Customizations;

public static class FixtureExtensions
{
    extension(IFixture fixture)
    {
        public IFixture CustomizeId<TId>()
            where TId : class, IUlidBuildable<TId>, IUlidIdentifierObject<TId>, IValuableIdentifierObject<TId, Ulid> =>
            fixture
                .CustomizeUlid()
                .CustomizeFromFactory<TId, IIdSupplier<Ulid>>(static s => TId.CreateBuilder().WithValue(s.Supply()).Build().ThrowIfFailed(_ => new InvalidOperationException()));

        public IFixture CustomizeId<TId>(DateTimeOffset timeStamp, Random? random = null)
            where TId : class, IUlidBuildable<TId>, IUlidIdentifierObject<TId>, IValuableIdentifierObject<TId, Ulid> =>
            fixture
                .CustomizeUlid(timeStamp, random)
                .CustomizeFromFactory<TId, IIdSupplier<Ulid>>(static s => TId.CreateBuilder().WithValue(s.Supply()).Build().ThrowIfFailed(_ => new InvalidOperationException()));

        public IFixture CustomizeEmail() =>
            fixture
                .CustomizeUlid()
                .CustomizeFromFactory<Email, IIdSupplier<Ulid>>(static s => new(new Faker().Internet.UniqueEmail(s.Supply().ToString())));

        public IFixture CustomizeEmail(DateTimeOffset timeStamp, Random? random = null) =>
            fixture
                .CustomizeUlid(timeStamp, random)
                .CustomizeFromFactory<Email, IIdSupplier<Ulid>>(static s => new(new Faker().Internet.UniqueEmail(s.Supply().ToString())));

        public IFixture CustomizeFromFactory<TObject>(Func<TObject> createFunc)
        {
            fixture
                .Customize<TObject>(c => c.FromFactory(createFunc));
            return fixture;
        }

        public IFixture CustomizeFromFactory<TObject, TValue>(Func<TValue, TObject> createFunc)
        {
            fixture
                .Customize<TObject>(c => c.FromFactory(createFunc));
            return fixture;
        }

        public IFixture CustomizeFromFactory<TObject, TValue1, TValue2>(Func<TValue1, TValue2, TObject> createFunc)
        {
            fixture
                .Customize<TObject>(c => c.FromFactory(createFunc));
            return fixture;
        }

        public IFixture CustomizeRegisterRequest() =>
            fixture.Customize(new RegisterRequestCustomization());

        public IFixture CustomizeUlid() =>
            fixture.CustomizeIdSupply(PredictableUlidSupplier.Instance);

        private IFixture CustomizeUlid(DateTimeOffset timeStamp, Random? random = null) =>
            fixture.CustomizeIdSupply(new PredictableUlidSupplier(timeStamp, random ?? new Random((int)(timeStamp.UtcTicks % int.MaxValue))));

        private IFixture CustomizeIdSupply<TId>(IIdSupplier<TId> supplier) =>
            fixture
                .CustomizeFromFactory(() => supplier)
                .CustomizeFromFactory<TId, IIdSupplier<TId>>(s => s.Supply());
    }

    private sealed class PredictableUlidSupplier(DateTimeOffset timeStamp, Random random) : IIdSupplier<Ulid>
    {
        private readonly DateTimeOffset _timeStamp = timeStamp;
        private readonly Random _random = random;

        public static DateTimeOffset TimeStamp { get; } = DateTimeOffset.UnixEpoch;

        public static IIdSupplier<Ulid> Instance { get; } = new PredictableUlidSupplier(TimeStamp, new());

        public Ulid Supply()
        {
            Span<byte> bytes = stackalloc byte[10];
#pragma warning disable CA5394 // Do not use insecure randomness
            _random.NextBytes(bytes);
#pragma warning restore CA5394 // Do not use insecure randomness
            return Ulid.NewUlid(_timeStamp, bytes);
        }
    }
}

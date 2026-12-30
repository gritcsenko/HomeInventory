using HomeInventory.Contracts.UserManagement;
using HomeInventory.Domain.Primitives.Ids;
using HomeInventory.Domain.UserManagement.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using Soenneker.Utils.AutoBogus.Abstract;
using Soenneker.Utils.AutoBogus.Context;
using Soenneker.Utils.AutoBogus.Override;

namespace HomeInventory.Tests.Framework.Customizations;

public static class AutoFakerExtensions
{
    extension(IAutoFaker autoFaker)
    {
        public IAutoFaker CustomizeId<TId>()
            where TId : class, IUlidBuildable<TId>, IUlidIdentifierObject<TId>, IValuableIdentifierObject<TId, Ulid> =>
            autoFaker
                .CustomizeUlid()
                .CustomizeFromFactory<TId, IIdSupplier<Ulid>>(static s => TId.CreateBuilder().WithValue(s.Supply()).Build().ThrowIfFailed(_ => new InvalidOperationException()));

        public IAutoFaker CustomizeId<TId>(DateTimeOffset timeStamp, Random? random = null)
            where TId : class, IUlidBuildable<TId>, IUlidIdentifierObject<TId>, IValuableIdentifierObject<TId, Ulid> =>
            autoFaker
                .CustomizeUlid(timeStamp, random)
                .CustomizeFromFactory<TId, IIdSupplier<Ulid>>(static s => TId.CreateBuilder().WithValue(s.Supply()).Build().ThrowIfFailed(_ => new InvalidOperationException()));

        public IAutoFaker CustomizeEmail() =>
            autoFaker
                .CustomizeUlid()
                .CustomizeFromFactory<Email, IIdSupplier<Ulid>>(static s => new(s.Supply() + "@email.com"));

        public IAutoFaker CustomizeEmail(DateTimeOffset timeStamp, Random? random = null) =>
            autoFaker
                .CustomizeUlid(timeStamp, random)
                .CustomizeFromFactory<Email, IIdSupplier<Ulid>>(static s => new(s.Supply() + "@email.com"));

        public IAutoFaker CustomizeRegisterRequest() =>
            autoFaker.CustomizeFromFactory<RegisterRequest, string, string>(static (email, password) => new($"{nameof(RegisterRequest.Email)}{email}@email.com", $"{nameof(RegisterRequest.Password)}{password}"));

        public IAutoFaker CustomizeApiBehaviorOptions()
        {
            autoFaker.Configure(static c => c.WithSkip<ApiBehaviorOptions>(nameof(ApiBehaviorOptions.InvalidModelStateResponseFactory)));
            return autoFaker;
        }

        public IAutoFaker CustomizeUlid() =>
            autoFaker.CustomizeIdSupply(PredictableUlidSupplier.Instance);

        /// <summary>
        /// Generates unique strings. By default, strings are dictionary words that can repeat and are too short for signing keys.
        /// </summary>
        public IAutoFaker CustomizeString() =>
            autoFaker.CustomizeFromFactory(static () => Guid.NewGuid().ToString());

        public IAutoFaker CustomizeFromFactory<TObject, TValue1, TValue2>(Func<TValue1, TValue2, TObject> createFunc) =>
            autoFaker.CustomizeFromFactory(() => createFunc(autoFaker.Generate<TValue1>(), autoFaker.Generate<TValue2>()));

        public IAutoFaker CustomizeFromFactory<TObject, TValue>(Func<TValue, TObject> createFunc) =>
            autoFaker.CustomizeFromFactory(() => createFunc(autoFaker.Generate<TValue>()));

        /// <summary>
        /// Generates <typeparamref name="TObject"/> with the factory, also when values of that type were generated before.
        /// </summary>
        public IAutoFaker CustomizeFromFactory<TObject>(Func<TObject> createFunc)
        {
            autoFaker.Configure(c => c.WithOverride(new FactoryOverride<TObject>(createFunc)));
            // The binder remembers how to generate each type it has already seen; a new one picks up the override.
            autoFaker.Binder = new();
            return autoFaker;
        }

        /// <summary>
        /// Creates a faker for rules on single members. It has its own configuration, because the rules are stored there.
        /// </summary>
        public AutoFaker<TObject> For<TObject>()
            where TObject : class =>
            new(new() { Overrides = autoFaker.Config.Overrides });

        private IAutoFaker CustomizeUlid(DateTimeOffset timeStamp, Random? random = null) =>
            autoFaker.CustomizeIdSupply(new PredictableUlidSupplier(timeStamp, random ?? new Random((int)(timeStamp.UtcTicks % int.MaxValue))));

        private IAutoFaker CustomizeIdSupply<TId>(IIdSupplier<TId> supplier) =>
            autoFaker
                .CustomizeFromFactory(() => supplier)
                .CustomizeFromFactory<TId, IIdSupplier<TId>>(static s => s.Supply());
    }

    private sealed class FactoryOverride<TObject>(Func<TObject> createFunc) : AutoFakerOverride<TObject>
    {
        private readonly Func<TObject> _createFunc = createFunc;

        public override bool Preinitialize => false;

        public override void Generate(AutoFakerOverrideContext context) => context.Instance = _createFunc();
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

namespace HomeInventory.Core;

public readonly struct None : IEquatable<None>
{
    public static None Default => default;

    public bool Equals(None other) => true;

    public override bool Equals(object? obj) => obj is None;

    public override int GetHashCode() => 0;

    public static bool operator ==(None left, None right) => true;

    public static bool operator !=(None left, None right) => false;
}

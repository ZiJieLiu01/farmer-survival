using System;
using System.Collections.Generic;

public struct EventKey : IEquatable<EventKey>, IEqualityComparer<EventKey>
{
    public IntId Id { get; }

    public EventKey(IntId id)
    {
        Id = id;
    }

    public override string ToString() => Id.ToString();

    public bool Equals(EventKey other) => other.Id == Id;
    public override bool Equals(object obj) => obj is EventKey other && Equals(other);

    public bool Equals(EventKey x, EventKey y) => x.Equals(y);
    public static bool operator ==(EventKey a, EventKey b) => a.Equals(b);
    public static bool operator !=(EventKey a, EventKey b) => !a.Equals(b);

    public int GetHashCode(EventKey obj) => obj.Id.GetHashCode();
    public override int GetHashCode() => Id.GetHashCode();
}
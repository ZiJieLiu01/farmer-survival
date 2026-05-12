using System;

[Serializable]
public struct IntId : IEquatable<IntId>
{
    private static int m_nextId = 0; // Auto-incrementing ID
    private readonly int m_value;

    public IntId(int value)
    {
        m_value = value;
    }

    public static IntId Generate() => new IntId(m_nextId++); // Auto-generate unique IDs

    public readonly bool Equals(IntId other) => m_value == other.m_value;

    // Override for object equality check
    public override bool Equals(object obj)
    {
        if (obj is IntId)
        {
            return Equals((IntId)obj);
        }
        return false;
    }
    public override readonly int GetHashCode() => m_value;
    public override readonly string ToString() => m_value.ToString();

    public static implicit operator int(IntId other) => other.m_value;
    public static implicit operator IntId(int other) => new(other);

    public static bool operator ==(IntId a, IntId b) => a.Equals(b);
    public static bool operator !=(IntId a, IntId b) => !a.Equals(b);
}

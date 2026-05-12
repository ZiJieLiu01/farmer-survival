using System;
using UnityEngine;

[Serializable]
public struct StringId : IEquatable<StringId>
{
    [SerializeField] private string m_value;
    [SerializeField][HideInInspector] private int m_hashCode;

    public StringId(string value)
    {
        m_value = value;
        m_hashCode = ComputeFnvHash(value);
    }

    public readonly bool Equals(StringId other) => m_value.AsSpan().SequenceEqual(other.m_value);
    public readonly override int GetHashCode() => m_hashCode;
    public readonly override string ToString() => m_value;


    public static implicit operator string(StringId other) => other.m_value;
    public static implicit operator StringId(string other) => string.IsNullOrEmpty(other) ? new StringId() : new StringId(other);

    /// <summary>
    /// Computes a 32-bit FNV-1a hash for a string.
    /// </summary>
    private static int ComputeFnvHash(string value)
    {
        const int FNV_OFFSET_BASIS = unchecked((int)2166136261);
        const int FNV_PRIME = 16777619;

        int hash = FNV_OFFSET_BASIS;
        foreach (char c in value)
        {
            hash ^= c;
            hash *= FNV_PRIME;
        }

        return hash;
    }
}
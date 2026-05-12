using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Field)]
public class AutoBindAttribute : PropertyAttribute
{
    public System.Type ComponentType { get; }

    public AutoBindAttribute(System.Type componentType = null)
    {
        ComponentType = componentType;
    }
}
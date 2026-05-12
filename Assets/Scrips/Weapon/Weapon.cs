using UnityEngine;

public abstract class Weapon : Item
{
    public abstract void AttackCursorPos();

    public override void Use()
    {
        AttackCursorPos();
    }
}

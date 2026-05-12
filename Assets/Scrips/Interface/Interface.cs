using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IKillable
{
    public void Death();
}

public interface IDamageable
{
    public void Damage(float damageTaken);
}

public interface IMoveable
{
    public void Move();
}
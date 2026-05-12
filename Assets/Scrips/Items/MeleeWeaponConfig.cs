using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/MeleeWeaponConfig")]
public class MeleeWeaponConfig : WeaponConfig
{
    public float attackSpeed = .5f;
    public float attackRange = 2f;
    public float knockbackForce = 10f;
}

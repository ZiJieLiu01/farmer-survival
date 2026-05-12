using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/RangeWeaponConfig")]
public class RangeWeaponConfig : WeaponConfig
{
    public GameObject projectile;
    public int projectileCount = 1;
    public float projectileSpeed = 20f;
    public bool spread = false;
    public float spreadAmount = 0;
    public float fireRate = 1f;
}

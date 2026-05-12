using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementController : MonoBehaviour
{
    [SerializeField] private float m_speed = 1f;

    public float GetSpeed() {  return m_speed; }
    public void SetSpeed(float speed) {  m_speed = speed; }
    public void ModifySpeed(float multiplier) { m_speed *= multiplier; }
}

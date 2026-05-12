using System.Collections;
using UnityEngine;

public abstract class DamageIndicator : MonoBehaviour
{
    [SerializeField] protected Transform m_innerIndicator;
    [SerializeField] protected Transform m_outerIndicator;

    protected float m_indicatorDuration;
    protected Vector3 m_initalScale;        // Use for lerp to keep track of the indicator

    protected Transform m_transform;

    private void Awake()
    {
        m_transform = transform;
    }

    public virtual void StartIndicator(float scale, float indicatorDuration, int damage)
    {
        m_indicatorDuration = indicatorDuration;
        ChangeScale(scale);
        StartCoroutine(StartIndicatorSequence(scale, damage));
    }

    protected abstract void ChangeScale(float scale);
    protected abstract IEnumerator StartIndicatorSequence(float scale, int damage);
}

using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class CircleDamageIndicator : DamageIndicator
{
    protected override void ChangeScale(float scale)
    {
        m_outerIndicator.localScale = new Vector3(scale, scale, scale);
    }

    protected override IEnumerator StartIndicatorSequence(float scale, int damage)
    {
        float timer = 0f;
        while (timer < m_indicatorDuration)
        {
            if(!GameManager.IsGamePaused)
            {
                timer += Time.deltaTime;
                float progress = timer / m_indicatorDuration;

                m_innerIndicator.localScale = Vector3.Lerp(m_initalScale, m_outerIndicator.localScale, progress);
            }

            yield return null;
        }

        // Deal damage to all the surrounding
        Collider2D[] hits = Physics2D.OverlapCircleAll(m_transform.position, scale / 2);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player") && hit.TryGetComponent(out IDamageable damageable))
            {
                damageable.Damage(damage);
            }
        }

        Destroy(gameObject); 
    }
}

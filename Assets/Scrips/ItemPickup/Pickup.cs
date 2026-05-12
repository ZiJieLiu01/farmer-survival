using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField] protected Transform m_itemTransform;
    [SerializeField] protected SpriteRenderer m_spriteRenderer;

    protected void Update()
    {
        if (GameManager.IsGamePaused)
            return;

        RotateItemIcon();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Player")
            return;

        OnPickUp(collision.gameObject);
        Destroy(gameObject);
    }

    protected abstract void OnPickUp(GameObject gameObject);
    protected virtual void RotateItemIcon() { }
}
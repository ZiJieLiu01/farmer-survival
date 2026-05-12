using UnityEngine;

public abstract class Item : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] protected ItemConfig m_itemConfig;
    [SerializeField] protected SpriteRenderer m_spriteRenderer;

    [Header("Item Offset")]
    [SerializeField] protected Vector3 m_rotationOffset;

    protected GameObject m_itemOwner;
    protected Transform m_transform;
    protected Vector3 m_mouseWorldPos;
    protected bool m_canLook = true;

    // Read-only
    public ItemConfig Config => m_itemConfig;

    // Update is called once per frame
    protected virtual void Update()
    {
        if (GameManager.IsGamePaused)
            return;

        LookAtCursor();
        FlipBasedOnCursor();
    }

    protected virtual void LookAtCursor() 
    {
        GetCursorWorldPosition();
    }

    protected virtual void Awake()
    {
        // Check if there is sprite for the item
        if (m_itemConfig.itemIcon == null)
        {
            m_spriteRenderer.sprite = GameManager.kDefaultItemSprite;
        }
        else if (m_spriteRenderer.sprite != m_itemConfig.itemIcon)
        {
            m_spriteRenderer.sprite = m_itemConfig.itemIcon;
        }

        m_itemOwner = transform.parent.gameObject;

        m_transform = transform;
    }

    /// <summary>
    /// Return if sprite should be flipped, return false if no sprite
    /// renderer
    /// </summary>
    protected virtual bool FlipBasedOnCursor()
    {
        if (!m_spriteRenderer)
            return false;

        // Flip sprite
        bool shouldFlip = m_mouseWorldPos.x < m_transform.position.x;
        m_spriteRenderer.flipX = shouldFlip;

        // Change Position if Flipped
        Vector3 newLocPos = m_transform.localPosition;
        newLocPos.x = shouldFlip ? Mathf.Abs(newLocPos.x) : -Mathf.Abs(newLocPos.x);
        m_transform.localPosition = newLocPos;

        return shouldFlip;
    }

    /// <summary>
    /// This method is used to convert the mouse cursor position to world space
    /// </summary>
    protected void GetCursorWorldPosition()
    {
        // Get the world position of the mouse cursor
        m_mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        m_mouseWorldPos.z = 0; // Ensure it's on the same plane (2D game)
    }

    public abstract void Use();
}

using UnityEngine;
using UnityEngine.InputSystem;

public class playerMouvement : MonoBehaviour
{
    public float speed = 5f;
    private Collider2D backgroundCollider;
    private Collider2D playerCollider;

    void Start()
    {
        GameObject Background = GameObject.FindWithTag("Background");
        if (Background != null)
        {
            backgroundCollider = Background.GetComponent<Collider2D>();
        }

        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // 1. Move normally
        if (Keyboard.current.wKey.isPressed)
            transform.Translate(Vector3.up * Time.deltaTime * speed);

        if (Keyboard.current.sKey.isPressed)
            transform.Translate(Vector3.down * Time.deltaTime * speed);

        if (Keyboard.current.aKey.isPressed)
            transform.Translate(Vector3.left * Time.deltaTime * speed);

        if (Keyboard.current.dKey.isPressed)
            transform.Translate(Vector3.right * Time.deltaTime * speed);

        // 2. Keep the player inside the background's boundaries
        if (backgroundCollider != null)
        {
            Bounds Background_Bounds = backgroundCollider.bounds;
            Vector3 playerHalfSize = playerCollider != null ? playerCollider.bounds.extents : Vector3.zero;

            float minX = Background_Bounds.min.x + playerHalfSize.x;
            float maxX = Background_Bounds.max.x - playerHalfSize.x;
            float minY = Background_Bounds.min.y + playerHalfSize.y;
            float maxY = Background_Bounds.max.y - playerHalfSize.y;

            Vector3 clampedPosition = transform.position;
            clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
            clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY, maxY);
            transform.position = clampedPosition;
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class playerMouvement : MonoBehaviour
{
    public float speed = 5f;
    private Collider2D backgroundCollider;
    private Collider2D playerCollider;
    public static bool canMove;
    public static bool canInteract;
    public bool walkinghorizontal;
    public CharacterAnimController animController;
    public Vector3 scale;

    void Start()
    {
        Vector3 scale = transform.localScale;
        Debug.Log(scale.x);

        walkinghorizontal = false;
        canMove = true;
        canInteract = true;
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
        if (canMove == false) return;
        if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(Vector3.up * Time.deltaTime * speed);
        }


        else if (Keyboard.current.sKey.isPressed)
        {
            transform.Translate(Vector3.down * Time.deltaTime * speed);
        }


        else if (Keyboard.current.aKey.isPressed)
        {

            transform.localScale = new Vector3(5f, 5f, 5f);
            walkinghorizontal = true;
            animController.IsWalking(walkinghorizontal);
            animController.IsIdle(1, false);
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }


        else if (Keyboard.current.dKey.isPressed)
        {
            transform.localScale = new Vector3(-5f, 5f, 5f);
            walkinghorizontal = true;
            animController.IsWalking(walkinghorizontal);
            animController.IsIdle(1, false);
            transform.Translate(Vector3.right * Time.deltaTime * speed);
        }
        else
        {
            walkinghorizontal = false;
            animController.IsWalking(walkinghorizontal);
            animController.IsIdle(1, true);
        }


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
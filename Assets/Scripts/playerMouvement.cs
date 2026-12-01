using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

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
    private string lastKeyPressed = "";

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
        StartCoroutine(WalkRoutine(1.4f, "down"));
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (canMove == false) return;

        if (Keyboard.current.wKey.wasPressedThisFrame) lastKeyPressed = "W";
        if (Keyboard.current.sKey.wasPressedThisFrame) lastKeyPressed = "S";
        if (Keyboard.current.aKey.wasPressedThisFrame) lastKeyPressed = "A";
        if (Keyboard.current.dKey.wasPressedThisFrame) lastKeyPressed = "D";

        if (lastKeyPressed == "W" && !Keyboard.current.wKey.isPressed) lastKeyPressed = GetAnyPressedKey();
        if (lastKeyPressed == "S" && !Keyboard.current.sKey.isPressed) lastKeyPressed = GetAnyPressedKey();
        if (lastKeyPressed == "A" && !Keyboard.current.aKey.isPressed) lastKeyPressed = GetAnyPressedKey();
        if (lastKeyPressed == "D" && !Keyboard.current.dKey.isPressed) lastKeyPressed = GetAnyPressedKey();


        // animasyon ekliyecek olursan, en altta da walk routine diye bişi var ona da  ekler misin


        if (lastKeyPressed == "W")
        {
            walkinghorizontal = false;
            animController.WalkingBackward(true);
            animController.WalkingForward(false);
            animController.IsIdle(1, false);
            transform.Translate(Vector3.up * Time.deltaTime * speed);
        }
        else if (lastKeyPressed == "S")
        {
            walkinghorizontal = false;
            animController.WalkingBackward(false);
            animController.WalkingForward(true);
            animController.IsIdle(1, false);
            transform.Translate(Vector3.down * Time.deltaTime * speed);
        }
        else if (lastKeyPressed == "A")
        {
            transform.localScale = new Vector3(5f, 5f, 5f);
            walkinghorizontal = true;
            animController.IsWalking(walkinghorizontal);
            animController.WalkingBackward(false);
            animController.WalkingForward(false);
            animController.IsIdle(1, false);
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }
        else if (lastKeyPressed == "D")
        {
            transform.localScale = new Vector3(-5f, 5f, 5f);
            walkinghorizontal = true;
            animController.IsWalking(walkinghorizontal);
            animController.WalkingBackward(false);
            animController.WalkingForward(false);
            animController.IsIdle(1, false);
            transform.Translate(Vector3.right * Time.deltaTime * speed);
        }
        else
        {
            walkinghorizontal = false;
            animController.IsWalking(walkinghorizontal);
            animController.WalkingBackward(false);
            animController.WalkingForward(false);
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

            if (canMove)
            {
                Vector3 clampedPosition = transform.position;
                clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
                clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY, maxY);
                transform.position = clampedPosition;
            }
        }
    }

    private string GetAnyPressedKey()
    {
        if (Keyboard.current.wKey.isPressed) return "W";
        if (Keyboard.current.sKey.isPressed) return "S";
        if (Keyboard.current.aKey.isPressed) return "A";
        if (Keyboard.current.dKey.isPressed) return "D";
        return "";
    }
    public IEnumerator WalkRoutine(float duration, string direction)
    {
        canMove = false;

        yield return null;

        float timer = 0f;

        while (timer < duration)
        {
            if (direction == "up")
            {
                walkinghorizontal = false;
                transform.Translate(Vector3.up * Time.deltaTime * speed);
            }
            else if (direction == "down")
            {
                animController.IsWalking(walkinghorizontal);
                animController.WalkingBackward(false);
                animController.WalkingForward(true);
                walkinghorizontal = false;
                transform.Translate(Vector3.down * Time.deltaTime * speed);
            }
            else if (direction == "right")
            {
                transform.localScale = new Vector3(-5f, 5f, 5f);
                walkinghorizontal = true;
                if (animController != null)
                {
                    animController.IsWalking(walkinghorizontal);
                    animController.IsIdle(1, false);
                }
                transform.Translate(Vector3.right * Time.deltaTime * speed);
            }
            else if (direction == "left")
            {
                transform.localScale = new Vector3(5f, 5f, 5f);
                walkinghorizontal = true;
                if (animController != null)
                {
                    animController.IsWalking(walkinghorizontal);
                    animController.IsIdle(1, false);
                }
                transform.Translate(Vector3.left * Time.deltaTime * speed);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        if (animController != null)
        {
            animController.IsWalking(false);
            animController.IsIdle(1, true);
        }

        canMove = true;
    }
}
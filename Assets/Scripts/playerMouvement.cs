using UnityEngine;
using UnityEngine.InputSystem;

public class playerMouvement : MonoBehaviour
{
    public float speed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.wKey.isPressed)
        {
            transform.Translate(Vector3.up * Time.deltaTime * speed);
        }
        if (Keyboard.current != null && Keyboard.current.sKey.isPressed)
        {
            transform.Translate(Vector3.down * Time.deltaTime * speed);
        }
        if (Keyboard.current != null && Keyboard.current.aKey.isPressed)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }
        if (Keyboard.current != null && Keyboard.current.dKey.isPressed)
        {
            transform.Translate(Vector3.right * Time.deltaTime * speed);
        }
    }
}

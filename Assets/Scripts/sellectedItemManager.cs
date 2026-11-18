using UnityEngine;
using UnityEngine.InputSystem;

public class sellectedItemUIManager : MonoBehaviour
{
    public GameObject sellectedItemObject;
    public GameObject player;
    public Vector3 offset = new Vector3(7.5f, -3.5f, 0f);
    private bool item_active;
    private int qKeyPressCount = 0;
    private SpriteRenderer itemColor;
    public static string sellectedItemName = "";

    void Start()
    {
        itemColor = sellectedItemObject.GetComponent<SpriteRenderer>();
        player = GameObject.FindWithTag("Player");
        sellectedItemObject.SetActive(false);
        item_active = false;
    }
    void Update()
    {
        if (!item_active && Keyboard.current.qKey.wasPressedThisFrame)
        {
            sellectedItemObject.SetActive(true);
            item_active = true;
        }
        if (item_active && Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (qKeyPressCount % 4 == 0)
            {
                itemColor.color = new Color(1f, 0.5f, 0f);// 2d assetlerle değiştiririz
                sellectedItemName = "Carrot";
            }
            else if (qKeyPressCount % 4 == 1)
            {
                itemColor.color = new Color(0.8f, 0.7f, 0.5f);
                sellectedItemName = "Pooootato";
            }
            else if (qKeyPressCount % 4 == 2)
            {
                itemColor.color = new Color(0.6f, 0.1f, 0.3f);
                sellectedItemName = "Beetroot";
            }
            else if (qKeyPressCount % 4 == 3)
            {
                itemColor.color = new Color(0f, 0f, 1f);
                sellectedItemName = "Lettuce";
            }
            qKeyPressCount++;
        }
    }

    
    void LateUpdate()
    {
      transform.position = player.transform.position + offset;
    }
}

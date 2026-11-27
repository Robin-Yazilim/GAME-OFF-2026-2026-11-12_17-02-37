using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class seedManager : MonoBehaviour
{
    public GameObject sellectedItemObject;
    public GameObject invPannel;
    private bool item_active;
    public static int qKeyPressCount = 0;
    private SpriteRenderer itemColor;
    public static string sellectedItemName = "";
    public TextMeshProUGUI seedAmountText;
    public static int seed1Amount = 5;
    public static int seed2Amount = 5;
    public static int seed3Amount = 5;
    public static int seed4Amount = 5;
    public static int fertiliserAmount = 5;
    public static int sellectedItemAmount = 0;


    void Start()
    {

        itemColor = sellectedItemObject.GetComponent<SpriteRenderer>();
        sellectedItemObject.SetActive(false);
        item_active = false;
        seedAmountText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerMouvement.canInteract == false)return;
        if (!item_active && Keyboard.current.qKey.wasPressedThisFrame)
        {
            sellectedItemObject.SetActive(true);
            item_active = true;
            seedAmountText.gameObject.SetActive(true);
        }
        if (item_active && Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (qKeyPressCount % 5 == 0)
            {
                itemColor.color = new Color(1f, 0.5f, 0f);// 2d assetlerle değiştiririz
                sellectedItemName = "Carrot";
            }
            else if (qKeyPressCount % 5 == 1)
            {
                itemColor.color = new Color(0.8f, 0.7f, 0.5f);
                sellectedItemName = "Pooootato";
            }
            else if (qKeyPressCount % 5 == 2)
            {
                itemColor.color = new Color(0.6f, 0.1f, 0.3f);
                sellectedItemName = "Beetroot";
            }
            else if (qKeyPressCount % 5 == 3)
            {
                itemColor.color = new Color(0f, 0f, 1f);
                sellectedItemName = "Lettuce";
            }
            else if (qKeyPressCount % 5 == 4)
            {
                itemColor.color = new Color(0f, 1f, 0f);
                sellectedItemName = "fertiliser";
            }
            qKeyPressCount++;
        }


        if (sellectedItemName == "Carrot")
        {
            sellectedItemAmount = seed1Amount;
            seedAmountText.text = sellectedItemAmount.ToString();

        }
        else if (sellectedItemName == "Pooootato")
        {
            sellectedItemAmount = seed2Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (sellectedItemName == "Beetroot")
        {
            sellectedItemAmount = seed3Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (sellectedItemName == "Lettuce")
        {
            sellectedItemAmount = seed4Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else
        {
            sellectedItemAmount = fertiliserAmount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }   
    }
}

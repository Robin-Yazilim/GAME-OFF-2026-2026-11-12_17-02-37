using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class InventoryManager : MonoBehaviour
{
    public GameObject sellectedItemObject;
    public GameObject invPannel;
    private bool item_active;
    private int qKeyPressCount = 0;
    private SpriteRenderer itemColor;
    public static string sellectedItemName = "";
    public TextMeshProUGUI seedAmountText;
    public static int seed1Amount = 5;
    public static int seed2Amount = 5;
    public static int seed3Amount = 5;
    public static int seed4Amount = 5;
    public static int sellectedSeedAmount = 0;


    void Start()
    {

        itemColor = sellectedItemObject.GetComponent<SpriteRenderer>();
        sellectedItemObject.SetActive(false);
        item_active = false;
        seedAmountText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!item_active && Keyboard.current.qKey.wasPressedThisFrame)
        {
            sellectedItemObject.SetActive(true);
            item_active = true;
            seedAmountText.gameObject.SetActive(true);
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


        if (sellectedItemName == "Carrot")
        {
            sellectedSeedAmount = seed1Amount;
            seedAmountText.text = sellectedSeedAmount.ToString();

        }
        else if (sellectedItemName == "Pooootato")
        {
            sellectedSeedAmount = seed2Amount;
            seedAmountText.text = sellectedSeedAmount.ToString();
        }
        else if (sellectedItemName == "Beetroot")
        {
            sellectedSeedAmount = seed3Amount;
            seedAmountText.text = sellectedSeedAmount.ToString();
        }
        else if (sellectedItemName == "Lettuce")
        {
            sellectedSeedAmount = seed4Amount;
            seedAmountText.text = sellectedSeedAmount.ToString();
        }
    }
}

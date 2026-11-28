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
    public static int seed1Amount = 5; //Potato
    public static int seed2Amount = 5; //Beetroot
    public static int seed3Amount = 5; // Carrot
    public static int seed4Amount = 5; //karpuzzz
    public static int fertiliserAmount = 5;
    public static int sellectedItemAmount = 0;


    void Start()
    {

        itemColor = sellectedItemObject.GetComponent<SpriteRenderer>();
        sellectedItemObject.SetActive(false);
        item_active = false;
        seedAmountText.gameObject.SetActive(false);
    }

    public void seedAmount_toText(string ItemName)
    {
        if (ItemName == "Carrot")
        {
            sellectedItemAmount = seed1Amount;
            seedAmountText.text = sellectedItemAmount.ToString();

        }
        else if (ItemName == "Pooootato")
        {
            sellectedItemAmount = seed2Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (ItemName == "Beetroot")
        {
            sellectedItemAmount = seed3Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (ItemName == "Lettuce")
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
    public void seedAmount_toText(int Slot)
    {
        if (Slot == 1)
        {
            sellectedItemAmount = seed2Amount;
            seedAmountText.text = sellectedItemAmount.ToString();

        }
        else if (Slot == 2)
        {
            sellectedItemAmount = seed1Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (Slot == 3)
        {
            sellectedItemAmount = seed4Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (Slot == 4)
        {
            sellectedItemAmount = seed3Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (Slot == 5)
        {
            sellectedItemAmount = fertiliserAmount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
    }

    public void seedAmount_Change(int Slot, int amount)
    {
        if (Slot == 1)
        {
            seed2Amount += amount;

        }
        else if (Slot == 2)
        {
            seed1Amount += amount;

        }
        else if (Slot == 3)
        {
            seed4Amount += amount;
        }
        else if (Slot == 4)
        {
            seed3Amount += amount;
        }
        else if (Slot == 5)
        {
            fertiliserAmount += amount;
        }
    }
    void Update()
    {
        if (playerMouvement.canInteract == false) return;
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
                if (itemColor != null)
                {
                    itemColor.color = new Color(1f, 0.5f, 0f);// 2d assetlerle değiştiririz
                    sellectedItemName = "Carrot";
                }
            }
            else if (qKeyPressCount % 5 == 1)
            {
                if (itemColor != null)
                {
                    itemColor.color = new Color(0.8f, 0.7f, 0.5f);
                    sellectedItemName = "Pooootato";
                }
            }
            else if (qKeyPressCount % 5 == 2)
            {
                if (itemColor != null)
                {
                    itemColor.color = new Color(0.6f, 0.1f, 0.3f);
                    sellectedItemName = "Beetroot";
                }
            }
            else if (qKeyPressCount % 5 == 3)
            {
                if (itemColor != null)
                {
                    itemColor.color = new Color(0f, 0f, 1f);
                    sellectedItemName = "Lettuce";
                }
            }
            else if (qKeyPressCount % 5 == 4)
            {
                if (itemColor != null)
                {
                    itemColor.color = new Color(0f, 1f, 0f);
                    sellectedItemName = "fertiliser";
                }
            }
            qKeyPressCount++;
        }

        seedAmount_toText(sellectedItemName);

    }
}

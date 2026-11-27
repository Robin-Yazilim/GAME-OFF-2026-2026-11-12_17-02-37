using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Reflection;

public class ShopManager : MonoBehaviour
{
    public GameObject ShopPannel;
    public GameObject BuyPannel;

    public GameObject SellPannel;
    private bool item_active;
    //private int qKeyPressCount = 0;
    private SpriteRenderer itemColor;
    public static string sellectedItemName = "";
    private TextMeshProUGUI seedAmountText;
    private Image background;
    private GameObject description;
    public static int seed1Amount = 5;
    public static int seed2Amount = 5;
    public static int seed3Amount = 5;
    public static int seed4Amount = 5;
    public static int sellectedSeedAmount = 0;

    public int MaxStack;

    public GameObject[] slots;
    private bool[] slotFull;
    private string[] slotItemNames;

    void Start()
    {
        ShopPannel.SetActive(false);
        SellPannel.SetActive(false);
        MaxStack = 32;
        slotFull = new bool[slots.Length];
        slotItemNames = new string[slots.Length];
        item_active = false;
    }

    public bool AddItem(Sprite itemIcon, string itemName)
    {

        for (int i = 0; i < slots.Length; i++)
        {
            seedAmountText = slots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>();

            if (slotFull[i] && slotItemNames[i] == itemName && GetSeedAmount(slotItemNames[i]) <= MaxStack)
            {
                ChangeSeedAmount(itemName, 1, seedAmountText);
                return true;
            }
        }
        for (int i = 0; i < slots.Length; i++)
        {
            seedAmountText = slots[i].transform.GetChild(2).GetComponent<TextMeshProUGUI>();
            if (!slotFull[i])
            {
                slotFull[i] = true;
                slotItemNames[i] = itemName;

                Image item = slots[i].transform.GetChild(0).GetComponent<Image>();
                item.sprite = itemIcon;
                item.enabled = true;

                ChangeSeedAmount(itemName, 1, seedAmountText);
                return true;
            }
        }

        return false;
        //Hem inventory maneglıyacak hem de slotlar doluysa false vericek
    }

    public bool UseItem(int slotIndex)
    {
        seedAmountText = slots[slotIndex].transform.GetChild(2).GetComponent<TextMeshProUGUI>();

        if (slotIndex >= 0 || slotIndex <= slots.Length)
        {
            string itemName = slotItemNames[slotIndex];

            if (GetSeedAmount(itemName) > 0)
            {
                ChangeSeedAmount(itemName, -1, seedAmountText);
            }
            //else if değil çünkü iki kez baksın istiyoruz
            if (GetSeedAmount(itemName) <= 0)
            {
                slotFull[slotIndex] = false;
                slotItemNames[slotIndex] = "";
                Image item = slots[slotIndex].transform.GetChild(0).GetComponent<Image>();
                item.sprite = null;
                item.enabled = false;
            }

            return true;
        }
        else
        {
            return false;
        }

    }

    private void ChangeSeedAmount(string itemName, int change, TextMeshProUGUI AmountText)
    {


        if (itemName == "Carrot")
        {
            seed1Amount += change;
            AmountText.text = seed1Amount.ToString();
        }
        else if (itemName == "Pooootato")
        {
            seed2Amount += change;
            AmountText.text = seed2Amount.ToString();

        }
        else if (itemName == "Beetroot")
        {
            seed3Amount += change;
            AmountText.text = seed3Amount.ToString();

        }
        else if (itemName == "Lettuce")
        {
            seed4Amount += change;
            AmountText.text = seed4Amount.ToString();

        }
    }

    private int GetSeedAmount(string itemName)
    {
        if (itemName == "Carrot")
        {
            return seed1Amount;

        }
        else if (itemName == "Pooootato")
        {
            return seed2Amount;
        }
        else if (itemName == "Beetroot")
        {
            return seed3Amount;
        }
        else if (itemName == "Lettuce")
        {
            return seed4Amount;
        }
        return 0;
    }

    void ChangeBackground(int j)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i != j)
            {
                background = slots[i].transform.GetChild(1).GetComponent<Image>();
                background.color = new Color(0f, 0.7877651f, 0.8584906f);
                description = slots[i].transform.GetChild(3).gameObject;
                description.SetActive(false);
            }
        }
        background = slots[j].transform.GetChild(1).GetComponent<Image>();
        background.color = new Color(0.51691f, 0.8737083f, 0.9056604f);
        description = slots[j].transform.GetChild(3).gameObject;
        description.SetActive(true);

    }

    public void ChangePannel(string Pannel)
    {
        if (Pannel == "Buy")
        {
            SellPannel.SetActive(false);
            BuyPannel.SetActive(true);
        }
        else if (Pannel == "Sell")
        {
            BuyPannel.SetActive(false);
            SellPannel.SetActive(true);
        }
    }
    void Update()
    {
        if (playerMouvement.canInteract == false) return;
        if (!ShopPannel.activeSelf && Keyboard.current.qKey.wasPressedThisFrame)
        {
            ShopPannel.SetActive(true);
            item_active = true;
            description = slots[7].transform.GetChild(3).gameObject;
            description.SetActive(false);

        }
        else if (ShopPannel.activeSelf && Keyboard.current.qKey.wasPressedThisFrame)
        {
            ShopPannel.SetActive(false);
            item_active = false;
            description = slots[7].transform.GetChild(3).gameObject;
            description.SetActive(false);

        }
        if (item_active && Keyboard.current.digit1Key.wasPressedThisFrame)
        {

            ChangeBackground(0);

        }
        else if (item_active && Keyboard.current.digit2Key.wasPressedThisFrame)
        {

            ChangeBackground(1);

        }

        else if (item_active && Keyboard.current.digit3Key.wasPressedThisFrame)
        {

            ChangeBackground(2);
        }

        else if (item_active && Keyboard.current.digit4Key.wasPressedThisFrame)
        {

            ChangeBackground(3);
        }
        else if (item_active && Keyboard.current.digit5Key.wasPressedThisFrame)
        {

            ChangeBackground(4);
        }
        else if (item_active && Keyboard.current.digit6Key.wasPressedThisFrame)
        {

            ChangeBackground(5);
        }
        else if (item_active && Keyboard.current.digit7Key.wasPressedThisFrame)
        {

            ChangeBackground(6);
        }
        else if (item_active && Keyboard.current.digit8Key.wasPressedThisFrame)
        {

            ChangeBackground(7);
        }

        /*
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
        */
    }
}


using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Reflection;



public class ShopManager : MonoBehaviour
{
    public GameObject ShopPannel;
    public GameObject BuyPannel;

    public string ActivePannel;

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
    private int ActiveSlot;
    private int price;
    private int sellAmount;

    public GameObject[] slots;
    private bool[] slotFull;
    private string[] slotItemNames;

    public moneyManager MoneyManager;

    public seedManager SeedManager;

    void Start()
    {
        ActivePannel = "Buy";
        ShopPannel.SetActive(false);
        SellPannel.SetActive(false);
        MaxStack = 32;
        slotFull = new bool[slots.Length];
        slotItemNames = new string[slots.Length];
        item_active = false;
        Debug.Log("START==========");
        SeedManager.seedAmountText = slots[0].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
        SeedManager.sellectedItemObject = slots[0];
    }

    public void BuyItem(int Slot)
    {
        Debug.Log(MoneyManager.MoneyAmount());
        if (MoneyManager.MoneyAmount() >= price)
        {
            TMP_Text priceText = slots[Slot].transform.GetChild(2).GetComponentInChildren<TMP_Text>();

            if (int.TryParse(priceText.text, out price))
            {
                MoneyManager.ManageMoney(-1, price);
                SeedManager.seedAmount_Change(Slot, 1);
                SeedManager.seedAmount_toText(Slot);



                Debug.Log("Buying İtem");
            }
            else
            {
                Debug.Log("could not et price");
            }
        }
    }

    public void SellItem(int Slot)
    {
        TMP_Text priceText = slots[Slot].transform.GetChild(2).GetComponentInChildren<TMP_Text>();
        TMP_Text amount = slots[Slot].transform.GetChild(3).GetComponentInChildren<TMP_Text>();

        if (int.TryParse(amount.text, out sellAmount))
        {
            if (sellAmount <= 0)
            {

                if (int.TryParse(priceText.text, out price))
                {
                    MoneyManager.ManageMoney(1, price);
                    SeedManager.seedAmount_Change(Slot, -1); //Bunu item amountla değiştirmeli 
                    SeedManager.seedAmount_toText(Slot);
                    Debug.Log("Selling İtem");
                }
                else
                {
                    Debug.Log("could not get price");
                }
            }
            else
            {
                Debug.Log("can't sell item yok sende ");
            }
        }

    }

    void ChangeBackground(int j)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i != j)
            {
                background = slots[i].transform.GetChild(1).GetComponent<Image>();
                background.color = new Color(0f, 0.7877651f, 0.8584906f);
                description = slots[i].transform.GetChild(4).gameObject;
                description.SetActive(false);
            }
        }
        background = slots[j].transform.GetChild(1).GetComponent<Image>();
        background.color = new Color(0.51691f, 0.8737083f, 0.9056604f);
        description = slots[j].transform.GetChild(4).gameObject;
        description.SetActive(true);

    }

    public void ChangePannel(string Pannel)
    {
        if (Pannel == "Buy")
        {
            SellPannel.SetActive(false);
            BuyPannel.SetActive(true);
            ActivePannel = "Buy";
            Debug.Log("BUUY==========");
        }
        else if (Pannel == "Sell")
        {
            BuyPannel.SetActive(false);
            SellPannel.SetActive(true);
            ActivePannel = "Sell";
            Debug.Log("SELL==========");
        }
    }
    void Update()
    {
        if (playerMouvement.canInteract == false) return;

        if (!ShopPannel.activeSelf && Keyboard.current.qKey.wasPressedThisFrame)
        {
            ShopPannel.SetActive(true);
            item_active = true;
            description = slots[7].transform.GetChild(4).gameObject;
            description.SetActive(false);

        }
        else if (ShopPannel.activeSelf && Keyboard.current.qKey.wasPressedThisFrame)
        {
            ShopPannel.SetActive(false);
            item_active = false;
            description = slots[7].transform.GetChild(4).gameObject;
            description.SetActive(false);

        }
        if (ActivePannel == "Buy")
        {
            if (item_active && Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                ActiveSlot = 1;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(0);

            }
            else if (item_active && Keyboard.current.digit2Key.wasPressedThisFrame)
            {

                ActiveSlot = 2;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(1);


            }

            else if (item_active && Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                ActiveSlot = 3;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(2);

            }

            else if (item_active && Keyboard.current.digit4Key.wasPressedThisFrame)
            {
                ActiveSlot = 4;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(3);

            }

            else if (item_active && Keyboard.current.digit5Key.wasPressedThisFrame)
            {
                ActiveSlot = 5;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(4);

            }
        }
        if (ActivePannel == "Sell")
        {
            if (item_active && Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                ActiveSlot = 6;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(6);

            }
            else if (item_active && Keyboard.current.digit2Key.wasPressedThisFrame)
            {

                ActiveSlot = 7;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(7);

            }
            else if (item_active && Keyboard.current.digit3Key.wasPressedThisFrame)
            {

                ActiveSlot = 8;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(8);

            }
            else if (item_active && Keyboard.current.digit4Key.wasPressedThisFrame)
            {

                ActiveSlot = 9;
                SeedManager.seedAmountText = slots[ActiveSlot - 1].transform.GetChild(3).GetComponentInChildren<TextMeshProUGUI>();
                SeedManager.sellectedItemObject = slots[ActiveSlot - 1];
                ChangeBackground(9);

            }


        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (ActivePannel == "Buy")
            {
                BuyItem(ActiveSlot - 1);
            }
            else
            {
                SellItem(ActiveSlot - 1);
            }

        }

    }
}



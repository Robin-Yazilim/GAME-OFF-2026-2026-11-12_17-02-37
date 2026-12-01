using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Reflection;

public class seedManager : MonoBehaviour
{
    public GameObject sellectedItemObject;
    public GameObject invPannel;
    private bool item_active;
    public static int qKeyPressCount = 0;
    private SpriteRenderer itemColor;
    private SpriteRenderer SeedImage;
    public static string sellectedItemName = "";
    public TextMeshProUGUI seedAmountText;
    public static int seed1Amount = 6; //Carot
    public static int seed2Amount = 6; //Potato
    public static int seed3Amount = 6; // Beetroot
    public static int seed4Amount = 6; //karpuzzz
    public static int fertiliserAmount = 6;
    public static int sellectedItemAmount = 0;
    public Sprite carrotSeed;
    public Sprite potatSeed;
    public Sprite beetrootSeed;
    public Sprite melonSeed;
    public Sprite fertiliser;



    void Start()
    {


        itemColor = sellectedItemObject.GetComponent<SpriteRenderer>();
        SeedImage = sellectedItemObject.GetComponent<SpriteRenderer>();
        sellectedItemObject.SetActive(false);
        item_active = false;
        seedAmountText.gameObject.SetActive(false);
    }
    public string giveSelectedItem()
    {
        return sellectedItemName;
    }
    public int giveSelectedItemAmount()
    {
        return sellectedItemAmount;
    }
    public void seedAmount_toText(string ItemName)
    {
        Debug.Log("String seedAmoutn to tect triggered ");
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
        if (Slot == 0)
        {
            sellectedItemAmount = seed1Amount;
            seedAmountText.text = sellectedItemAmount.ToString();

        }
        else if (Slot == 1)
        {
            sellectedItemAmount = seed2Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (Slot == 2)
        {
            sellectedItemAmount = seed3Amount;
            seedAmountText.text = sellectedItemAmount.ToString();
        }
        else if (Slot == 3)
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


    public int GiveSeedAmount(string SeedName)
    {

        if (SeedName == "seed3")
        {
            return seed3Amount;

        }
        else if (SeedName == "seed2")
        {
            return seed2Amount;
        }
        else if (SeedName == "seed4")
        {
            return seed4Amount;
        }
        else if (SeedName == "seed1")
        {
            return seed1Amount;
        }
        else if (SeedName == "fertiliser")
        {
            return fertiliserAmount;
        }
        else
        {
            return 0;
        }
    }


    public int GiveSeedAmount(int Slot)
    {
        if (Slot == 0)
        {
            return seed1Amount;

        }
        else if (Slot == 1)
        {
            return seed2Amount;
        }
        else if (Slot == 2)
        {
            return seed3Amount;
        }
        else if (Slot == 3)
        {
            return seed4Amount;
        }
        else if (Slot == 4)
        {
            return fertiliserAmount;
        }
        else
        {
            return 0;
        }
    }


    public void seedAmount_Change(string seed, int amount)
    {
        if (seed == "seed3")
        {
            seed3Amount += amount;
            Debug.Log(seed3Amount);

        }
        else if (seed == "seed2")
        {
            seed2Amount += amount;
            Debug.Log(seed2Amount);

        }
        else if (seed == "seed4")
        {
            seed4Amount += amount;
            Debug.Log(seed4Amount);
        }
        else if (seed == "seed1")
        {
            seed1Amount += amount;
            Debug.Log(seed1Amount);
        }
        else if (seed == "fertiliser")
        {
            fertiliserAmount += amount;
            Debug.Log(fertiliserAmount);
        }
    }
    public void seedAmount_Change(int Slot, int amount)
    {
        if (Slot == 0)
        {
            seed1Amount += amount;
            Debug.Log(seed3Amount);

        }
        else if (Slot == 1)
        {
            seed2Amount += amount;
            Debug.Log(seed2Amount);

        }
        else if (Slot == 2)
        {
            seed3Amount += amount;
            Debug.Log(seed4Amount);
        }
        else if (Slot == 3)
        {
            seed4Amount += amount;
            Debug.Log(seed1Amount);
        }
        else if (Slot == 4)
        {
            fertiliserAmount += amount;
            Debug.Log(fertiliserAmount);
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
                    //itemColor.color = new Color(1f, 0.5f, 0f);// 2d assetlerle değiştiririz
                    sellectedItemName = "Carrot";

                    SeedImage.sprite = carrotSeed;

                    seedAmount_toText(sellectedItemName);
                }
            }
            else if (qKeyPressCount % 5 == 1)
            {
                if (itemColor != null)
                {
                    //itemColor.color = new Color(0.8f, 0.7f, 0.5f);
                    sellectedItemName = "Pooootato";



                    SeedImage.sprite = potatSeed;

                    seedAmount_toText(sellectedItemName);
                }
            }
            else if (qKeyPressCount % 5 == 2)
            {
                if (itemColor != null)
                {
                    //itemColor.color = new Color(0.6f, 0.1f, 0.3f);
                    sellectedItemName = "Beetroot";
                    SeedImage.sprite = beetrootSeed;
                    seedAmount_toText(sellectedItemName);
                }
            }
            else if (qKeyPressCount % 5 == 3)
            {
                if (itemColor != null)
                {
                    //itemColor.color = new Color(0f, 0f, 1f);
                    sellectedItemName = "Lettuce";
                    SeedImage.sprite = melonSeed;
                    seedAmount_toText(sellectedItemName);
                }
            }
            else if (qKeyPressCount % 5 == 4)
            {
                if (itemColor != null)
                {
                    //itemColor.color = new Color(0f, 1f, 0f);
                    sellectedItemName = "fertiliser";
                    SeedImage.sprite = fertiliser;
                    seedAmount_toText(sellectedItemName);
                }
            }

            qKeyPressCount++;
        }



    }
}

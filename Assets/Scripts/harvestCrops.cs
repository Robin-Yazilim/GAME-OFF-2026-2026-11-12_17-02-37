using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class harvestCrops : MonoBehaviour
{
    private GameObject previousNearestCrop = null;
    public float highlightDistance = 2f;
    public static int crop1Amount = 4; //havuç
    public static int crop2Amount = 0; //potato
    public static int crop3Amount = 0; //beetroot
    public static int crop4Amount = 0; //karpuz
    public TextMeshProUGUI crop1AmountText;
    public TextMeshProUGUI crop2AmountText;
    public TextMeshProUGUI crop3AmountText;
    public TextMeshProUGUI crop4AmountText;

    public TextMeshProUGUI cropAmountText;


    void Start()
    {

    }

    public GameObject FindNearestCrop()
    {
        GameObject[] crops = GameObject.FindGameObjectsWithTag("crop");

        GameObject nearestCrop = null;
        float shortestDistance = Mathf.Infinity;
        Vector2 currentPos = transform.position;

        foreach (GameObject crop in crops)
        {
            float distance = Vector2.Distance(currentPos, crop.transform.position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestCrop = crop;
            }
        }

        return nearestCrop;
    }

    public int giveItemAmount(string Crop)
    {
        if (Crop == "crop1Amount" || Crop == "carrot" || Crop == "havuç")
        {
            return crop1Amount;
        }
        else if (Crop == "crop2Amount" || Crop == "potato")
        {
            return crop2Amount;
        }
        else if (Crop == "crop3Amount" || Crop == "beetroot")
        {
            return crop3Amount;
        }
        else
        {
            return crop4Amount;
        }
    }

    public int giveItemAmount(int Slot)
    {
        switch (Slot)
        {
            case 5:
                return crop1Amount;
            case 6:
                return crop2Amount;
            case 7:
                return crop3Amount;
            case 8:
                return crop4Amount;
            default:
                return 0;
        }
    }

    public void changeItemAmount(int Slot, int amount)
    {
        switch (Slot)
        {
            case 5:
                crop1Amount += amount;
                break;
            case 6:
                crop2Amount += amount;
                break;
            case 7:
                crop3Amount += amount;
                break;
            case 8:
                crop4Amount += amount;
                break;
            default:
                Debug.LogWarning("Invalid slot number: " + Slot);
                break;
        }

    }

    public void changeItemAmount(string Crop, int amount)
    {
        if (Crop == "crop1Amount" || Crop == "carrot" || Crop == "havuç")
        {
            crop1Amount += amount;
        }
        else if (Crop == "crop2Amount" || Crop == "potato")
        {
            crop2Amount += amount;
        }
        if (Crop == "crop3Amount" || Crop == "beetroot")
        {
            crop3Amount += amount;
        }
        if (Crop == "crop4Amount" || Crop == "melon" || Crop == "karpuz")
        {
            crop4Amount += amount;
        }

    }

    public void itemAmount_toText(int Slot)
    {
        switch (Slot)
        {
            case 5:
                cropAmountText.text = crop1Amount.ToString();
                break;
            case 6:
                cropAmountText.text = crop2Amount.ToString();
                break;
            case 7:
                cropAmountText.text = crop3Amount.ToString();
                break;
            case 8:
                cropAmountText.text = crop4Amount.ToString();
                break;
            default:
                Debug.LogWarning("Invalid slot number: " + Slot);
                break;
        }

    }

    void Update()
    {
        if (playerMouvement.canInteract == false) return;
        GameObject closestCrop = FindNearestCrop();
        GameObject targetCrop = null;



        if (closestCrop != null)
        {
            float distanceToCrop = Vector2.Distance(transform.position, closestCrop.transform.position);


            if (distanceToCrop < highlightDistance)
            {
                targetCrop = closestCrop;
            }
        }


        if (targetCrop != previousNearestCrop)
        {

            if (previousNearestCrop != null)
            {
                SpriteRenderer oldRenderer = previousNearestCrop.GetComponent<SpriteRenderer>();
                if (oldRenderer != null)
                {
                    //oldRenderer.color = new Color(1f, 1f, 1f, 0f);
                }
            }


            previousNearestCrop = targetCrop;
        }


        if (targetCrop != null)
        {
            SpriteRenderer cropRenderer = targetCrop.GetComponent<SpriteRenderer>();
            if (cropRenderer != null)
            {
                //cropRenderer.color = Color.white;
            }
        }


        if (targetCrop != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            cropTypes crop = targetCrop.GetComponent<cropTypes>();
            if (crop.isPickable)
            {
                Transform parentTransform = targetCrop.transform.parent;
                if (parentTransform != null)
                {
                    tileManager tileComponent = parentTransform.GetComponent<tileManager>();
                    if (tileComponent != null)
                    {
                        tileComponent.isPlanted = false;
                    }
                }

                if (targetCrop.name == "crop1" || targetCrop.name == "crop1(Clone)")
                {
                    crop1Amount++;
                }
                else if (targetCrop.name == "crop2" || targetCrop.name == "crop2(Clone)")
                {
                    crop2Amount++;
                }
                else if (targetCrop.name == "crop3" || targetCrop.name == "crop3(Clone)")
                {
                    crop3Amount++;
                }
                else if (targetCrop.name == "crop4" || targetCrop.name == "crop4(Clone)")
                {
                    crop4Amount++;
                }

                Destroy(targetCrop);
                previousNearestCrop = null;
                targetCrop = null;
                return;
            }
        }
        if (crop1AmountText != null && crop2AmountText != null && crop3AmountText != null && crop4AmountText != null)
        {
            crop1AmountText.text = crop1Amount.ToString();
            crop2AmountText.text = crop2Amount.ToString();
            crop3AmountText.text = crop3Amount.ToString();
            crop4AmountText.text = crop4Amount.ToString();
        }


    }
}

//Crop Types'ı salladım simdilik gerçek tipleriyle değiştirek sonra
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private GameObject previousNearestCrop = null;
    public float highlightDistance = 2f;
    public static int crop1Amount = 0;
    public static int crop2Amount = 0;
    public static int crop3Amount = 0;
    public static int crop4Amount = 0;
    public TextMeshProUGUI crop1AmountText;
    public TextMeshProUGUI crop2AmountText;
    public TextMeshProUGUI crop3AmountText;
    public TextMeshProUGUI crop4AmountText;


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

    void Update()
    {
        if (playerMouvement.canInteract == false)return;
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
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private GameObject previousNearestCrop = null;
    public float highlightDistance = 2f;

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
                    oldRenderer.color = new Color(1f, 1f, 1f, 0f);
                }
            }


            previousNearestCrop = targetCrop;
        }


        if (targetCrop != null)
        {
            SpriteRenderer cropRenderer = targetCrop.GetComponent<SpriteRenderer>();
            if (cropRenderer != null)
            {
                cropRenderer.color = Color.white;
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
                    moneyManager.Instance.AddMoney(5);
                }
                else if (targetCrop.name == "crop2" || targetCrop.name == "crop2(Clone)")
                {
                    moneyManager.Instance.AddMoney(10);
                }
                else if (targetCrop.name == "crop3" || targetCrop.name == "crop3(Clone)")
                {
                    moneyManager.Instance.AddMoney(20);
                }
                else if (targetCrop.name == "crop4" || targetCrop.name == "crop4(Clone)")
                {
                    moneyManager.Instance.AddMoney(30);
                }

                Destroy(targetCrop);
                previousNearestCrop = null;
                targetCrop = null;
                return;
            }
        }
    }
}

//Crop Types'ı salladım simdilik gerçek tipleriyle değiştirek sonra
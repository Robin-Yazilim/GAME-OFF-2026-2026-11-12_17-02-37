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
                    oldRenderer.color = Color.red; 
                }
            }

            
            previousNearestCrop = targetCrop;
        }

       
        if (targetCrop != null)
        {
            SpriteRenderer cropRenderer = targetCrop.GetComponent<SpriteRenderer>();
            if (cropRenderer != null)
            {
                cropRenderer.color = Color.green; 
            }
        }
        
        if (targetCrop != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            moneyManager.Instance.AddMoney(10);
            Destroy(targetCrop);
            previousNearestCrop = null;
            targetCrop = null;
            return;
        
        }
    }
}

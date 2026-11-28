using System.Collections.Generic;
using UnityEngine;

public class cropGrowth : MonoBehaviour
{
    public cropTypes cropAttributes;
    public float cropTimer;
    public GameObject cropTile;

    private float CropAlpha; //bunu değiştirecez asıl spritelarla
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cropTimer = 0f;
        CropAlpha = 255f; // bu niye var anamadım
        

    }

    // Update is called once per frame
    void Update()
    {
        cropTile = transform.parent.gameObject;
        tileManager tileComponent = cropTile.GetComponent<tileManager>();

        if (!cropAttributes.isPickable)
        {
            if (tileComponent != null && tileComponent.isFertilized && gameObject.name.StartsWith("crop2"))
            {
                cropTimer += Time.deltaTime * 2;
            }
            else if (tileComponent != null && tileComponent.isFertilized)
            {
                cropTimer += Time.deltaTime;
            }
            if (gameObject.name.StartsWith("crop3"))
            {
                int adjacentcrop3Count = CountCropByName(FindAdjacent(), "crop3");
                cropTimer += Time.deltaTime * 0.25f * adjacentcrop3Count;
            }
            if (gameObject.name.StartsWith("crop4"))
            {
                int adjacentcrop4count = CountCropByName(FindAdjacent(), "crop4");
                int diognalcrop4count = CountCropByName(FindDiognal(), "crop4");
                cropTimer += Time.deltaTime * 0.25f * diognalcrop4count;
                cropTimer -= Time.deltaTime * 0.25f * adjacentcrop4count;

            }
            cropTimer += Time.deltaTime;

            float growthPercentage = cropTimer / cropAttributes.cropGrowtime;

            if (growthPercentage <= 0.125f)
            {
                SetAlpha(0.25f);
            }
            else if (growthPercentage <= 0.25f)
            {
                SetAlpha(0.3f);
            }
            else if (growthPercentage <= 0.5f)
            {
                SetAlpha(0.45f);
            }
            else if (growthPercentage <= 0.99f)
            {
                SetAlpha(0.7f);
            }
            else
            {
                SetAlpha(1f);
            }


            if (cropTimer >= cropAttributes.cropGrowtime)
            {
                SetAlpha(1f);
                cropAttributes.isPickable = true;
                cropTimer = 0f;
            }
        }

    }
    void SetAlpha(float alpha)
    {
        Color currentColor = cropAttributes.CropColor.color;

        cropAttributes.CropColor.color = new Color(
            currentColor.r,
            currentColor.g,
            currentColor.b,
            alpha
        );
    }

   List<GameObject> FindAdjacent()
    {
        List<GameObject> foundCrops = new List<GameObject>();
        Vector2 position = transform.position;

        Collider2D[] adjacentCrops = Physics2D.OverlapCircleAll(position, 1.1f);

        foreach (Collider2D adjacentcrop in adjacentCrops)
        {
            if (adjacentcrop.gameObject == gameObject) continue;

            if (adjacentcrop.CompareTag("crop"))
            {
                float distance = Vector2.Distance(position, adjacentcrop.transform.position);
                if (distance <= 1.1f)
                {
                    foundCrops.Add(adjacentcrop.gameObject);
                }
            }
        }

        return foundCrops;
    }

       List<GameObject> FindDiognal()
    {
        List<GameObject> foundCrops = new List<GameObject>();
        Vector2 position = transform.position;

        Collider2D[] adjacentCrops = Physics2D.OverlapCircleAll(position, 1.5f);

        foreach (Collider2D adjacentcrop in adjacentCrops)
        {
            if (adjacentcrop.gameObject == gameObject) continue;

            if (adjacentcrop.CompareTag("crop"))
            {
                float distance = Vector2.Distance(position, adjacentcrop.transform.position);
                if (distance > 1.1f)
                {
                    foundCrops.Add(adjacentcrop.gameObject);
                }
                
            }
        }

        return foundCrops;
    }


    int CountCropByName(List<GameObject> crops, string cropName)
    {
        int count = 0;

        foreach (GameObject crop in crops)
        {
            if (crop != null && crop.name.StartsWith(cropName))
            {
                count++;
            }
        }

        return count;
    }

}


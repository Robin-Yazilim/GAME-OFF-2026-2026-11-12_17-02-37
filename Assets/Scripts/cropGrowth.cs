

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
        cropTile = FindNearestTile();
        tileManager tileComponent = cropTile.GetComponent<tileManager>();
        if (!cropAttributes.isPickable)
        {
            if (tileComponent != null && tileComponent.isFertilized)
            {
                cropTimer += Time.deltaTime * 2f;
            }
            else
            {
                cropTimer += Time.deltaTime;
            }

            float growthPercentage =
                cropTimer / cropAttributes.cropGrowtime;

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
     public GameObject FindNearestTile()
    {
        GameObject[] Tiles = GameObject.FindGameObjectsWithTag("Tile");

        GameObject closestTile = null;
        float shortestDistance = 1f;
        Vector2 currentPos = transform.position;

        foreach (GameObject tile in Tiles)
        {
            float distance = Vector2.Distance(currentPos, tile.transform.position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                closestTile = tile;
            }
        }

        return closestTile;
    }
}

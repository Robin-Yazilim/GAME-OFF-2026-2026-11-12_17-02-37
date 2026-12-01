using System.Collections.Generic;
using UnityEngine;

public class cropGrowth : MonoBehaviour
{
    public cropTypes cropAttributes;
    public float cropTimer;
    public GameObject cropTile;
    public bool isPickable;

    public SpriteRenderer cropSpriteRenderer;
    public Sprite[] growthStages = new Sprite[3];

    public bool tripleSpeedWhenFertilized;
    public bool bonusFromAdjacentSameCrop;
    public bool bonusDiagonalMinusAdjacentSameCrop;

    private tileManager tileComponent;
    private string selfPrefix;

    void Start()
    {
        cropAttributes = GetComponent<cropTypes>();
        cropTimer = 0f;
        isPickable = false;
        selfPrefix = GetCropPrefix(gameObject.name);

        if (cropSpriteRenderer == null)
        {
            cropSpriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (cropSpriteRenderer == null && cropAttributes != null)
        {
            cropSpriteRenderer = cropAttributes.CropColor;
        }

        RefreshTileReference();
        ApplyGrowthStage(0);
    }

    void Update()
    {
        if (isPickable || cropAttributes == null) return;

        RefreshTileReference();

        float growthSpeedMultiplier = 1f;
        if (tileComponent != null && tileComponent.isFertilized && tripleSpeedWhenFertilized == false)
        {
            growthSpeedMultiplier = 2f;
        }

        if (tileComponent != null && tileComponent.isFertilized && tripleSpeedWhenFertilized)
        {
            growthSpeedMultiplier = 3f;
        }

        if (bonusFromAdjacentSameCrop && !string.IsNullOrEmpty(selfPrefix))
        {
            int adjacentCount = CountCropsWithPrefix(FindCropsInRadius(1.1f, maxDistance: 1.1f), selfPrefix);
            growthSpeedMultiplier += 0.25f * adjacentCount;
        }

        if (bonusDiagonalMinusAdjacentSameCrop && !string.IsNullOrEmpty(selfPrefix))
        {
            int adjacentCount = CountCropsWithPrefix(FindCropsInRadius(1.1f, maxDistance: 1.1f), selfPrefix);
            int diagonalCount = CountCropsInRadiusDiagonal(1.5f, minDistance: 1.1f, selfPrefix);
            growthSpeedMultiplier += 0.25f * diagonalCount;
            growthSpeedMultiplier -= 0.25f * adjacentCount;
        }

        growthSpeedMultiplier = Mathf.Max(0.1f, growthSpeedMultiplier);

        cropTimer += Time.deltaTime * growthSpeedMultiplier;
        Debug.Log(gameObject.name + ": " + growthSpeedMultiplier);

        float progress = Mathf.Clamp01(cropTimer / cropAttributes.cropGrowtime);
        UpdateSpriteByProgress(progress);

        if (cropTimer >= cropAttributes.cropGrowtime)
        {
            ApplyGrowthStage(2);
            isPickable = true;
            cropTimer = 0f;
        }
        if (isPickable == true)
        {
            cropAttributes.isPickable = true;
        }
    }

    private void RefreshTileReference()
    {
        if (transform.parent != null && cropTile != transform.parent.gameObject)
        {
            cropTile = transform.parent.gameObject;
            tileComponent = cropTile.GetComponent<tileManager>();
        }
    }

    private void UpdateSpriteByProgress(float progress)
    {
        if (progress >= 0.999f)
        {
            ApplyGrowthStage(2);
        }
        else if (progress >= 0.50f)
        {
            ApplyGrowthStage(1);
        }
        else
        {
            ApplyGrowthStage(0);
        }
    }

    private void ApplyGrowthStage(int stageIndex)
    {
        if (cropSpriteRenderer == null || growthStages == null || growthStages.Length == 0)
            return;

        int clampedIndex = Mathf.Clamp(stageIndex, 0, growthStages.Length - 1);
        if (growthStages[clampedIndex] != null)
        {
            cropSpriteRenderer.sprite = growthStages[clampedIndex];
        }
    }

    private string GetCropPrefix(string objName)
    {
        if (objName.StartsWith("crop1")) return "crop1";
        if (objName.StartsWith("crop2")) return "crop2";
        if (objName.StartsWith("crop3")) return "crop3";
        if (objName.StartsWith("crop4")) return "crop4";
        return "";
    }

    private List<GameObject> FindCropsInRadius(float radius, float maxDistance)
    {
        List<GameObject> result = new List<GameObject>();
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject || !hit.CompareTag("crop")) continue;

            if (Vector2.Distance(transform.position, hit.transform.position) <= maxDistance)
            {
                result.Add(hit.gameObject);
            }
        }

        return result;
    }

    private int CountCropsInRadiusDiagonal(float radius, float minDistance, string targetPrefix)
    {
        int count = 0;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject || !hit.CompareTag("crop")) continue;

            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist > minDistance && hit.gameObject.name.StartsWith(targetPrefix))
            {
                count++;
            }
        }

        return count;
    }

    private int CountCropsWithPrefix(List<GameObject> crops, string targetPrefix)
    {
        int count = 0;
        foreach (GameObject crop in crops)
        {
            if (crop != null && crop.name.StartsWith(targetPrefix))
            {
                count++;
            }
        }
        return count;
    }
}
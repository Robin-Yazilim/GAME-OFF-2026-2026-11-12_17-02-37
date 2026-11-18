using UnityEngine;
using UnityEngine.InputSystem;

public class cropPlanting : MonoBehaviour
{
    private GameObject nearestTile;
    public GameObject crop1;
    public GameObject crop2;
    public GameObject crop3;
    public GameObject crop4;
    private string sellectedItemName;
    void Start()
    {
        
    }

    void Update()
    {
        int sellectedseedAmount = InventoryManager.sellectedSeedAmount;
        sellectedItemName = InventoryManager.sellectedItemName;
        if (Keyboard.current == null) return;

        nearestTile = FindNearestTile();
        if (nearestTile == null) return;


        tileManager tileComponent = nearestTile.GetComponent<tileManager>();

    
        if (tileComponent != null && tileComponent.isPlanted) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && sellectedseedAmount > 0)
        {
            Vector2 nearestTilePosition = nearestTile.transform.position;
            string sellectedItemName = InventoryManager.sellectedItemName;

            GameObject plantedCrop = null;

            if (sellectedItemName == "Carrot")
            {
                plantedCrop = Instantiate(crop1, nearestTilePosition, Quaternion.identity);
            }
            else if (sellectedItemName == "Pooootato")
            {
                plantedCrop = Instantiate(crop2, nearestTilePosition, Quaternion.identity);
            }
            else if (sellectedItemName == "Beetroot")
            {
                plantedCrop = Instantiate(crop3, nearestTilePosition, Quaternion.identity);
            }
            else if (sellectedItemName == "Lettuce")
            {
                plantedCrop = Instantiate(crop4, nearestTilePosition, Quaternion.identity);
            }
            if (plantedCrop != null && tileComponent != null)
            {
                tileComponent.isPlanted = true;
                plantedCrop.transform.SetParent(nearestTile.transform);
            }
            
            if (sellectedItemName == "Carrot")
            {
                InventoryManager.seed1Amount--;
            }
            else if (sellectedItemName == "Pooootato")
            {
                InventoryManager.seed2Amount--;
            }
            else if (sellectedItemName == "Beetroot")
            {
                InventoryManager.seed3Amount--;
            }
            else if (sellectedItemName == "Lettuce")
            {
                InventoryManager.seed4Amount--;
            }
           
        }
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
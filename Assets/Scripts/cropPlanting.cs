using UnityEngine;
using UnityEngine.InputSystem;

public class cropPlanting : MonoBehaviour
{
    public static GameObject nearestTile;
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
        if (playerMouvement.canInteract == false)return;
        int sellectedItemAmount = seedManager.sellectedItemAmount;
        sellectedItemName = seedManager.sellectedItemName;
        if (Keyboard.current == null) return;

        nearestTile = FindNearestTile();
        if (nearestTile == null) return;


        tileManager tileComponent = nearestTile.GetComponent<tileManager>();

    
        if (tileComponent != null && tileComponent.isPlanted == false){
            if (Keyboard.current.spaceKey.wasPressedThisFrame && sellectedItemAmount > 0)
            {
            Vector2 nearestTilePosition = nearestTile.transform.position;
            string sellectedItemName = seedManager.sellectedItemName;

            GameObject plantedCrop = null;

            if (sellectedItemName == "Carrot")
            {
                plantedCrop = Instantiate(crop1, nearestTilePosition, Quaternion.identity);
                seedManager.seed1Amount--;
            }
            else if (sellectedItemName == "Pooootato")
            {
                plantedCrop = Instantiate(crop2, nearestTilePosition, Quaternion.identity);
                seedManager.seed2Amount--;
            }
            else if (sellectedItemName == "Beetroot")
            {
                plantedCrop = Instantiate(crop3, nearestTilePosition, Quaternion.identity);
                seedManager.seed3Amount--;
            }
            else if (sellectedItemName == "Lettuce")
            {
                plantedCrop = Instantiate(crop4, nearestTilePosition, Quaternion.identity);
                seedManager.seed4Amount--;
            }
            if (plantedCrop != null && tileComponent != null && sellectedItemName != "fertiliser")
            {
                tileComponent.isPlanted = true;
                plantedCrop.transform.SetParent(nearestTile.transform);
            }
           
            }
        }
        if (sellectedItemName == "fertiliser" && Keyboard.current.spaceKey.wasPressedThisFrame && sellectedItemAmount > 0)
            {
                if (tileComponent != null && tileComponent.isPlanted)
                {
                    tileComponent.isFertilized = true;
                    seedManager.fertiliserAmount--;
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
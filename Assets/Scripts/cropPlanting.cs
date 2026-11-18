using UnityEngine;
using UnityEngine.InputSystem;

public class cropPlanting : MonoBehaviour
{
    private GameObject nearestTile;
    public GameObject crop1;
    public GameObject crop2;
    public GameObject crop3;
    public GameObject crop4;

    void Start()
    {
        
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        nearestTile = FindNearestTile();
        if (nearestTile == null) return;


        tileManager tileComponent = nearestTile.GetComponent<tileManager>();

    
        if (tileComponent != null && tileComponent.isPlanted) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Vector2 nearestTilePosition = nearestTile.transform.position;
            string sellectedItemName = sellectedItemUIManager.sellectedItemName;

            GameObject plantedCrop = null;

            if (sellectedItemName == "Carrot")
            {
                Debug.Log("Carrot planted");
                plantedCrop = Instantiate(crop1, nearestTilePosition, Quaternion.identity);
            }
            else if (sellectedItemName == "Pooootato")
            {
                Debug.Log("Pooootato planted");
                plantedCrop = Instantiate(crop2, nearestTilePosition, Quaternion.identity);
            }
            else if (sellectedItemName == "Beetroot")
            {
                Debug.Log("Beetroot planted");
                plantedCrop = Instantiate(crop3, nearestTilePosition, Quaternion.identity);
            }
            else if (sellectedItemName == "Lettuce")
            {
                Debug.Log("Lettuce planted");
                plantedCrop = Instantiate(crop4, nearestTilePosition, Quaternion.identity);
            }
            if (plantedCrop != null && tileComponent != null)
            {
                tileComponent.isPlanted = true;
                plantedCrop.transform.SetParent(nearestTile.transform);
            }
        }
    }

    public GameObject FindNearestTile()
    {
        GameObject[] Tiles = GameObject.FindGameObjectsWithTag("Tile");

        GameObject closestTile = null;
        float shortestDistance = Mathf.Infinity;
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
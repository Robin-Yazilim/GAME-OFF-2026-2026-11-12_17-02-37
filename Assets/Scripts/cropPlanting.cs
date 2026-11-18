using UnityEngine;
using UnityEngine.InputSystem;

public class cropPlanting : MonoBehaviour
{
    private GameObject nearestTile;
    public GameObject crop1;
    public GameObject crop2;
    public GameObject crop3;
    public GameObject crop4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        nearestTile = FindNearestTile();
        Vector2 nearestTilePosition = nearestTile.transform.position;
        string sellectedItemName = sellectedItemUIManager.sellectedItemName;
        if (Keyboard.current == null) return;
        if (nearestTile == null) return;
        if (Keyboard.current.spaceKey.wasPressedThisFrame && sellectedItemName == "Carrot")
        {
            Debug.Log("Carrot planted");
            Instantiate(crop1, nearestTilePosition, Quaternion.identity);
        }
        else if (Keyboard.current.spaceKey.wasPressedThisFrame && sellectedItemName == "Pooootato")
        {
            Debug.Log("Pooootato planted");
            Instantiate(crop2, nearestTilePosition, Quaternion.identity);
        }
        else if (Keyboard.current.spaceKey.wasPressedThisFrame && sellectedItemName == "Beetroot")
        {
            Debug.Log("Beetroot planted");
            Instantiate(crop3, nearestTilePosition, Quaternion.identity);
        }
        else if (Keyboard.current.spaceKey.wasPressedThisFrame && sellectedItemName == "Lettuce")
        {
            Debug.Log("Lettuce planted");
            Instantiate(crop4, nearestTilePosition, Quaternion.identity);
        }
       
        
    }
    public GameObject FindNearestTile()
    {
        GameObject[] Tiles = GameObject.FindGameObjectsWithTag("Tile");

        GameObject nearestTile = null;
        float shortestDistance = Mathf.Infinity;
        Vector2 currentPos = transform.position;

        foreach (GameObject tile in Tiles)
        {
            float distance = Vector2.Distance(currentPos, tile.transform.position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestTile = tile;
            }
        }

        return nearestTile;
    }
}

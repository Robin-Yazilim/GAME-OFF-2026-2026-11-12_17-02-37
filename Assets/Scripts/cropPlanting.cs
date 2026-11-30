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
    public seedManager SeedManager;

    public CharacterAnimController animController;
    void Start()
    {


    }

    void Update()
    {
        if (playerMouvement.canInteract == false) return;
        int sellectedItemAmount = SeedManager.giveSelectedItemAmount();
        sellectedItemName = SeedManager.giveSelectedItem();
        if (Keyboard.current == null) return;

        nearestTile = FindNearestTile();
        if (nearestTile == null) return;


        tileManager tileComponent = nearestTile.GetComponent<tileManager>();


        if (tileComponent != null && tileComponent.isPlanted == false)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame && sellectedItemAmount > 0)
            {

                animController.TriggerPlanting();
                Vector2 nearestTilePosition = nearestTile.transform.position;
                string sellectedItemName = SeedManager.giveSelectedItem(); //burası için func

                GameObject plantedCrop = null;

                if (sellectedItemName == "Carrot")
                {
                    plantedCrop = Instantiate(crop1, nearestTilePosition, Quaternion.identity);
                    SeedManager.seedAmount_Change("seed1", -1);
                    Debug.Log("Carrot planted");
                    SeedManager.seedAmount_toText(sellectedItemName);
                }
                else if (sellectedItemName == "Pooootato")
                {
                    plantedCrop = Instantiate(crop2, nearestTilePosition, Quaternion.identity);
                    SeedManager.seedAmount_Change("seed2", -1);
                    SeedManager.seedAmount_toText(sellectedItemName);
                    Debug.Log("Pooootato planted");
                }
                else if (sellectedItemName == "Beetroot")
                {
                    plantedCrop = Instantiate(crop3, nearestTilePosition, Quaternion.identity);
                    SeedManager.seedAmount_Change("seed3", -1);
                    SeedManager.seedAmount_toText(sellectedItemName);
                    Debug.Log("Beetroot planted");
                }
                else if (sellectedItemName == "Lettuce")
                {
                    plantedCrop = Instantiate(crop4, nearestTilePosition, Quaternion.identity);
                    SeedManager.seedAmount_Change("seed4", -1);
                    SeedManager.seedAmount_toText(sellectedItemName);
                }
                if (plantedCrop != null && tileComponent != null && sellectedItemName != "fertiliser")
                {
                    tileComponent.isPlanted = true;
                    plantedCrop.transform.SetParent(nearestTile.transform);
                    SeedManager.seedAmount_toText(sellectedItemName);
                }




            }

        }
        if (sellectedItemName == "fertiliser" && Keyboard.current.spaceKey.wasPressedThisFrame && sellectedItemAmount > 0 && tileComponent.isFertilized == false)
        {
            if (tileComponent != null && tileComponent.isPlanted)
            {

                animController.TriggerPlanting();

                tileComponent.isFertilized = true;
                SeedManager.seedAmount_Change("fertiliser", -1);
                SeedManager.seedAmount_toText(sellectedItemName);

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
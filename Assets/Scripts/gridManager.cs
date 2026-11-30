using UnityEngine;

public class gridManager : MonoBehaviour
{

    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private int gridWidth;
    [SerializeField] private int gridHeight;
    [SerializeField] private float start_x;
    [SerializeField] private float start_y;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        generateGrid();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void generateGrid()
    {
        for (float x = start_x; x < (gridWidth + start_x); x++)
        {
            for (float y = start_y; y < (gridHeight + start_y); y++)
            {
                var spawnedTile = Instantiate(tilePrefab, new Vector3(x, y), Quaternion.identity);
                spawnedTile.name = $"Tile {x} {y}";
            }
        }
    
    }
}

using UnityEngine;

public class cropGrowth : MonoBehaviour
{
    public cropTypes cropAttributes;
    public float cropTimer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cropTimer = 0f;

    }

    // Update is called once per frame
    void Update()
    {
        cropTimer += Time.deltaTime;
        if (cropTimer >= cropAttributes.cropGrowtime)
        {
            cropAttributes.isPickable = true;
            cropTimer = 0f;
        }

    }
}

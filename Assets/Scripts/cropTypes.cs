using UnityEngine;

public class cropTypes : MonoBehaviour
{
    public GameObject crop;
    public SpriteRenderer CropColor;
    public CropTypes CropTypes;
    public int CropAmount = 1;

    public bool isPickable;

    public float baseCropGrowtime = 30f;
    public float cropGrowtime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (crop != null && CropColor != null)
        {
            switch (CropTypes)
            {
                case CropTypes.Carrot:
                    crop.name = "crop1";
                    CropColor.color = new Color(1f, 0.5f, 0f);
                    cropGrowtime = baseCropGrowtime * 1f;
                    isPickable = false;
                    //Bu crop colorları sonra farklı Assetlerle değiştirecez
                    break;

                case CropTypes.Pooootato:
                    crop.name = "crop2";
                    CropColor.color = new Color(0.8f, 0.7f, 0.5f);
                    cropGrowtime = baseCropGrowtime * 1.5f;
                    isPickable = false;
                    break;

                case CropTypes.Beetroot:
                    crop.name = "crop3";
                    cropGrowtime = baseCropGrowtime * 2f;
                    CropColor.color = new Color(0.6f, 0.1f, 0.3f);
                    isPickable = false;

                    break;

                case CropTypes.Lettuce:
                    crop.name = "crop4";
                    cropGrowtime = baseCropGrowtime * 2.5f;
                    CropColor.color = Color.blue;
                    isPickable = false;
                    break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(cropGrowtime);

    }
}

public enum CropTypes
{
    Carrot,
    Pooootato,
    Beetroot,
    Lettuce

}
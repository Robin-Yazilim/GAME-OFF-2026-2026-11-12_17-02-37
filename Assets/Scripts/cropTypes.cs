using UnityEngine;

public class cropTypes : MonoBehaviour
{
    public GameObject crop;
    public SpriteRenderer CropColor;
    public CropTypes CropTypes;
    public int CropAmount = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (crop != null && CropColor != null)
        {
            switch (CropTypes)
            {
                case CropTypes.Carrot:
                    crop.name = "crop1";
                    CropColor.color = new Color(1f, 0.5f, 0f);
                    //Bu crop colorları sonra farklı Assetlerle değiştirecez
                    break;

                case CropTypes.Pooootato:
                    crop.name = "crop2";
                    CropColor.color = new Color(0.8f, 0.7f, 0.5f);
                    break;

                case CropTypes.Beetroot:
                    crop.name = "crop3";
                    CropColor.color = new Color(0.6f, 0.1f, 0.3f);
                    break;

                case CropTypes.Lettuce:
                    crop.name = "crop4";
                    CropColor.color = Color.green;
                    break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}

public enum CropTypes
{
    Carrot,
    Pooootato,
    Beetroot,
    Lettuce

}
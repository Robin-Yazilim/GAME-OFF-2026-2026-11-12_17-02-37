using UnityEngine;

public class cloneTest : MonoBehaviour
{
    float timer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        

        
    }

    // Update is called once per frame
    void Update()
    {
        
        timer += Time.deltaTime;
        if (timer >= 0.02f && (gameObject.name == "crop1"|| gameObject.name == "crop2"|| gameObject.name == "crop3"|| gameObject.name == "crop4"))
        {
            GameObject clone = Instantiate(gameObject, transform.position, Quaternion.identity);
            clone.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            timer = 0f;
        }



    }





}

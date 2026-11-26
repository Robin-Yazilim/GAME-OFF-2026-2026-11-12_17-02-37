using UnityEngine;
using UnityEngine.SceneManagement;
public class DayCycle : MonoBehaviour
{

    public static float CurrentDayTimer;
    public float dayLength = 30f; 
    public int dayquota = 50;
    public static int currentDay = 1;
     private SceneChanger sceneChanger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneChanger = GetComponent<SceneChanger>();

        
    }

    // Update is called once per frame
    void Update()
    {
        CurrentDayTimer += Time.deltaTime;
        if (CurrentDayTimer >= dayLength)
        {
            CurrentDayTimer = 0f;

            if (moneyManager.money >= dayquota)
            {
                moneyManager.money -= dayquota;
                currentDay++;
                //yeni güne geçmeliyiz
            }
            else
            {
              
                currentDay = 1;
                moneyManager.money = 0;
                Debug.Log("Game Over");
                sceneChanger.LoadSceneByName("GameOver");
            }



        }
        
    }
}

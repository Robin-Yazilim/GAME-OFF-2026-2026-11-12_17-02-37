using UnityEngine;
using UnityEngine.SceneManagement;
public class DayCycle : MonoBehaviour
{

    public static float CurrentDayTimer;
    public float dayLength = 10f; 
    public static int dayquota = 0;
    public static int currentDay = 0;
    public static bool dayEnded = false;
     private SceneChanger sceneChanger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneChanger = GetComponent<SceneChanger>();
        Debug.Log("day length:");
        Debug.Log(dayLength);
        

        
    }

    // Update is called once per frame
    void Update()
    {
        CurrentDayTimer += Time.deltaTime;
        Debug.Log(CurrentDayTimer);
        
        if (CurrentDayTimer >= dayLength)
        {
            Debug.Log("dayEnded");

            CurrentDayTimer = 0f;

            if (moneyManager.money >= dayquota)
            {
                moneyManager.money -= dayquota;
                currentDay++;
                dayEnded = true;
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

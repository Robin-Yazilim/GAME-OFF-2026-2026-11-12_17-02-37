using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class DayCycle : MonoBehaviour
{

    public static float CurrentDayTimer;
    public float dayLength = 10f; 
    public static int dayQuota = 0;
    public static int currentDay = 0;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI dayText;
    public TextMeshProUGUI leftoverText;
    int currentMoney;
    int leftoverMoney;
    private SceneChanger sceneChanger;
    public GameObject nextDayPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneChanger = GetComponent<SceneChanger>();
        Debug.Log("day length:");
        Debug.Log(dayLength);
        nextDayPanel.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        CurrentDayTimer += Time.deltaTime;
        Debug.Log(CurrentDayTimer);
        
        if (CurrentDayTimer >= dayLength)
        {

            CurrentDayTimer = 0f;

            if (moneyManager.money >= dayQuota)
            {
                playerMouvement.canMove = false;
                nextDayPanel.SetActive(true);
                currentMoney = moneyManager.money;
                leftoverMoney = currentMoney - dayQuota;

                moneyText.text = "Current Money: " + currentMoney.ToString();
                dayText.text = "Current Day: " + currentDay.ToString();
                leftoverText.text = "Leftover Money: " + leftoverMoney.ToString();
                moneyManager.money -= dayQuota;
                currentDay++;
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

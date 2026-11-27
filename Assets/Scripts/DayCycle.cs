using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class DayCycle : MonoBehaviour
{

    public static float CurrentDayTimer;
    public float dayLength = 10f; 
    public static int dayQuota = 0;
    public static int currentDay = 1;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI dayText;
    public TextMeshProUGUI leftoverText;
    int currentMoney;
    int leftoverMoney;
    public SceneChanger sceneChanger;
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

            
            playerMouvement.canMove = false;
            nextDayPanel.SetActive(true);
            currentMoney = moneyManager.money;
            leftoverMoney = currentMoney - dayQuota;
            moneyText.text = "Current Money: " + currentMoney.ToString();
            dayText.text = "Days Passed: " + currentDay.ToString();
            leftoverText.text = "Leftover Money: " + leftoverMoney.ToString();            
        }
        
    }
    public void EndOfDay()
    {
        if (moneyManager.money >= dayQuota)
            {

                moneyManager.money -= dayQuota;
                currentDay++;
                CurrentDayTimer = 0f;

            }
            else
            {
            
                CurrentDayTimer = 0f;
                currentDay = 1;
                moneyManager.money = 0;
                sceneChanger.LoadSceneByName("Menu");
                seedManager.seed1Amount = 0;
                seedManager.seed2Amount = 0;
                seedManager.seed3Amount = 0;
                seedManager.seed4Amount = 0;
                seedManager.fertiliserAmount = 0;
                seedManager.qKeyPressCount = 0;
            }



    }





}

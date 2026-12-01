using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class DayCycle : MonoBehaviour
{

    public static float CurrentDayTimer;
    public static float dayLength = 300f; 
    public static int dayQuota = 50;
    public static int currentDay = 1;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI dayText;
    public TextMeshProUGUI leftoverText;
    public TextMeshProUGUI buttonText;
    public TextMeshProUGUI dayQuotaText;
    public GameObject timeUI;
    private float timeAngle;
    int currentMoney;
    int leftoverMoney;
    public SceneChanger sceneChanger;
    public GameObject nextDayPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneChanger = GetComponent<SceneChanger>();
        nextDayPanel.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        CurrentDayTimer += Time.deltaTime;
        if((CurrentDayTimer / dayLength) <= 1)
        {
        timeAngle = ((CurrentDayTimer / dayLength) * -300f) - 120 ;
        }
        if(timeUI != null)
        {
        timeUI.transform.localRotation = Quaternion.Euler(0f, 0f, timeAngle);
        }
        if (CurrentDayTimer >= dayLength)
        {

            
            playerMouvement.canMove = false;
            playerMouvement.canInteract = false;
            nextDayPanel.SetActive(true);
            currentMoney = moneyManager.money;
            dayQuota = 50 + 50 * currentDay * currentDay * currentDay;
            leftoverMoney = currentMoney - dayQuota;
            if(leftoverMoney <= 0)
            {
                leftoverMoney = 0;
            }
            moneyText.text =  "Money: " + currentMoney.ToString();
            dayText.text = "Days Passed: " + currentDay.ToString();
            leftoverText.text = "Leftover Money: " + leftoverMoney.ToString();
            dayQuotaText.text = "Day Quota: " + dayQuota.ToString();

            if (moneyManager.money >= dayQuota)
            {
                buttonText.text = "Next Day...";
            }
            else
            {
                buttonText.text = "Main Menu";
            }

        }
        
    }
    public void EndOfDay()
    {
        if (moneyManager.money >= dayQuota)
            {

                moneyManager.money -= dayQuota;
                currentDay++;
                CurrentDayTimer = 0f;
                playerMouvement.canMove = true;
                playerMouvement.canInteract = true;
                nextDayPanel.SetActive(false);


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

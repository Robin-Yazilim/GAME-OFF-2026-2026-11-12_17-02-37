using UnityEngine;
using TMPro;

public class nextDayScreenScript : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI dayText;
    public TextMeshProUGUI leftoverText;
    int leftoverMoney;
    int dayQuota;
    int currentDay;
    int currentMoney;
    private bool dayEnded;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);


        
    }

    // Update is called once per frame
    void Update()
    {
        dayEnded = DayCycle.dayEnded;
        if ( dayEnded == true)
        {
            Debug.Log("DayPanelOK");
            playerMouvement.canMove = false;
            gameObject.SetActive(true);
            currentMoney = moneyManager.money;
            dayQuota = DayCycle.dayquota;
            currentDay = DayCycle.currentDay;
            leftoverMoney = currentMoney - dayQuota;

            moneyText.text = "Current Money: " + currentMoney.ToString();
            dayText.text = "Current Day: " + currentDay.ToString();
            leftoverText.text = "Leftover Money: " + leftoverMoney.ToString();
        }

        
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class moneyTextManager : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public static int moneyAmount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        moneyAmount = moneyManager.Instance.money;
        moneyText.text = "Money:" + moneyAmount.ToString();
        
    }
}

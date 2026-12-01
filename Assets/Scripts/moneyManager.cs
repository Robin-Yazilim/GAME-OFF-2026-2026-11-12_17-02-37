using UnityEngine;
using TMPro;

public class moneyManager : MonoBehaviour
{
    // Bu sayede diğer script'lerden bu sınıfa çok kolay ulaşabileceğiz
    public static moneyManager Instance;
    public TextMeshProUGUI moneyText;

    public static int money = 5000;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //Eğer buysa -1 selse 1 giriyorsun hem çıkarmayı burdan yönetiyoruz hem eklemeyi
    public void ManageMoney(int Sell_Buy, int amount)
    {
        money += amount * Sell_Buy;

    }

    public int MoneyAmount()
    {
        return money;
    }
    void Update()
    {
        moneyText.text = "Money:" + money.ToString();
    }
}

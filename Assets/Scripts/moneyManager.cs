using UnityEngine;
using TMPro;

public class moneyManager : MonoBehaviour
{
    // Bu sayede diğer script'lerden bu sınıfa çok kolay ulaşabileceğiz
    public static moneyManager Instance;
    public TextMeshProUGUI moneyText;

    public static int money = 100;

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

    // Para eklemek için çağıracağımız fonksiyon
    public void AddMoney(int amount)
    {
        money += amount;
    }
    void Update()
    {
        moneyText.text = "Money:" + money.ToString();
    }
}

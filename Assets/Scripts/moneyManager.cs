using UnityEngine;

public class moneyManager : MonoBehaviour
{
    // Bu sayede diğer script'lerden bu sınıfa çok kolay ulaşabileceğiz
    public static moneyManager Instance;

    public int money = 0; // Toplam paramız

    void Awake()
    {
        // Singleton ayarı: Sahhnede tek bir moneyManager olmasını sağlar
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
        Debug.Log("money:" + money);
    }
}

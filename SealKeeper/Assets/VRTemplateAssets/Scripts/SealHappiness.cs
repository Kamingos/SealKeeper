
using UnityEngine;

public class SealHappiness : MonoBehaviour
{
    [Header("Настройки счастья")]
    [SerializeField] private int happiness = 0;
    [SerializeField] private int happinessPerFood = 10;
    [SerializeField] private int maxHappiness = 100;

    public int Happiness => happiness;

    public void IncreaseHappiness()
    {
        if (happiness >= maxHappiness)
        {
            Debug.Log("Тюлень счастлив!");
            return;
        }

        happiness = Mathf.Min(
            happiness + happinessPerFood,
            maxHappiness
        );

        Debug.Log("Счастье тюленя: " + happiness + " / " + maxHappiness);
    }
}

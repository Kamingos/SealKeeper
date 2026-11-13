
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SealHappinessUI : MonoBehaviour
{
    [Header("—сылка на тюлен€")]
    [SerializeField] private SealHappiness seal;

    [Header("Ёлементы интерфейса")]
    [SerializeField] private Slider happinessSlider;
    [SerializeField] private TMP_Text happinessText;

    private void Start()
    {
        

        happinessSlider.minValue = 0;
        happinessSlider.maxValue = 100;

        UpdateHappinessUI();
    }

    private void Update()
    {
        UpdateHappinessUI();
    }

    private void UpdateHappinessUI()
    {
        if (seal == null || happinessSlider == null || happinessText == null)
            return;

        int happiness = seal.Happiness;

        happinessSlider.value = happiness;
        happinessText.text = "—частье: " + happiness + " / 100";
    }
}

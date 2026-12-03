
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SealHappinessUI : MonoBehaviour
{
    [Header("�������� ����������")]
    [SerializeField] private Slider happinessSlider;
    [SerializeField] private TMP_Text happinessText;

    /// <param name="value">Счастье 0..100</param>
    public void SetHappyValue(float value)
    {
        // Шкала Slider настраивается в диапазоне 0..100.
        happinessSlider.value = value;
        happinessText.text = value.ToString("0");
    }
}

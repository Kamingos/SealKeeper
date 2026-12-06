using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Presentation.Views.SealIndicators
{
    /// <summary>
    /// Вьюшка показателей тюленя. Хранит по сериализованной ссылке на слайдер
    /// для каждого числового параметра <see cref="Domain_Models.Seal.SealStateData"/>:
    /// HP, счастье, сытость, уровень.
    /// Логики здесь нет — вьюшка только принимает значение от Presenter и пишет его в слайдер.
    /// </summary>
    public sealed class SealStateView : MonoBehaviour
    {
        [Header("Слайдеры показателей (0..100)")]
        [SerializeField] private Slider _healthPointsSlider;
        [SerializeField] private Slider _happySlider;
        [SerializeField] private Slider _satietySlider;
        [SerializeField] private Slider _levelSlider;

        /// <summary>Здоровье (HealthPoits), 0..SealStateData.MaxValue.</summary>
        public void SetHealthPointsValue(float value) => _healthPointsSlider.value = value;

        /// <summary>Счастье (Happy), 0..SealStateData.MaxValue.</summary>
        public void SetHappyValue(float value) => _happySlider.value = value;

        /// <summary>Сытость (Satiety), 0..SealStateData.MaxValue.</summary>
        public void SetSatietyValue(float value) => _satietySlider.value = value;

        /// <summary>Очки уровня (Level), 0..SealStateData.MaxLevel.</summary>
        public void SetLevelValue(float value) => _levelSlider.value = value;
    }
}

/// <summary>
/// Хранит ссылку на TMP_Text в сцене.
/// Только выводит переданный Presenter текст через SetText.
/// </summary>

using TMPro;
using UnityEngine;


namespace Assets.Scripts.Presentation.Views.Time
{
    public sealed class TimeView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        public void SetText(string value) => _text.text = value;
    }
}
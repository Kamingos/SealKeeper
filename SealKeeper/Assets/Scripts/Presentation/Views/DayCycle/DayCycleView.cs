using TMPro;
using UnityEngine;


namespace Assets.Scripts.Presentation.Views.DayCycle
{
    public sealed class TimeView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        public TMP_Text Text => _text;
    }
}
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Presentation.Views.SealIndicators
{
    /// <summary>
    /// Шкала сытости. Вешается на World Space Canvas рядом с тюленем.
    /// Fill — Image с Image Type = Filled, Fill Method = Horizontal.
    /// </summary>
    public class SatietyBarView : MonoBehaviour
    {
        [SerializeField] private Image _fill;
        [SerializeField] private bool _faceCamera = true;

        private Camera _camera;

        /// <param name="value">Сытость 0..100</param>
        public void SetValue(float value)
        {
            _fill.fillAmount = Mathf.Clamp01(value / 100f);
        }

        private void LateUpdate()
        {
            if (!_faceCamera) return;

            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return;

            // Шкала разворачивается лицом к игроку
            transform.rotation = Quaternion.LookRotation(transform.position - _camera.transform.position);
        }
    }
}
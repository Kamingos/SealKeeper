/// <summary>
/// ’ранит ссылку на направленный свет в сцене. ѕоворачивает его, мен€ет €ркость
/// и цвет света, а также €ркость окружени€, отражений, неба и цвет тумана
/// по переданным значени€м.
/// </summary>

using UnityEngine;

namespace Assets.Scripts.Presentation.Time
{
    public sealed class SunView : MonoBehaviour
    {
        [SerializeField] private Light _sun;
        [SerializeField] private Color _horizonColor = new(1f, 0.55f, 0.25f);
        [SerializeField] private Color _nightFogColor = new(0.02f, 0.03f, 0.06f);

        private Material _sky;
        private Color _dayFogColor;

        private void Awake()
        {
            _dayFogColor = RenderSettings.fogColor;

            if (RenderSettings.skybox != null)
            {
                _sky = new Material(RenderSettings.skybox);
                RenderSettings.skybox = _sky;
            }
        }

        public void SetSun(float angle, float intensity)
        {
            _sun.transform.rotation = Quaternion.Euler(angle, 170f, 0f);
            _sun.intensity = intensity;
            _sun.color = Color.Lerp(_horizonColor, Color.white, intensity);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Color.Lerp(new Color(0.02f, 0.02f, 0.06f), Color.white * 0.6f, intensity);
            RenderSettings.reflectionIntensity = Mathf.Lerp(0.05f, 1f, intensity);
            RenderSettings.fogColor = Color.Lerp(_nightFogColor, _dayFogColor, intensity);

            if (_sky != null && _sky.HasProperty("_Exposure"))
                _sky.SetFloat("_Exposure", Mathf.Lerp(0.05f, 1f, intensity));
        }
    }
}
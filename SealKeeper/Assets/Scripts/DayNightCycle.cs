using TMPro;
using UnityEngine;

public sealed class DayNightCycle : MonoBehaviour
{
    [Header("Длительность (реальные минуты)")]
    [Tooltip("Сколько реальных минут длится день (17 игровых часов)")]
    [SerializeField] private float _dayMinutes = 21f;
    [Tooltip("Сколько реальных минут длится ночь (7 игровых часов)")]
    [SerializeField] private float _nightMinutes = 9f;

    [Header("Границы дня (игровые часы)")]
    [Range(0f, 12f)][SerializeField] private float _sunriseHour = 5f;
    [Range(12f, 24f)][SerializeField] private float _sunsetHour = 22f;
    [Range(0f, 24f)][SerializeField] private float _startHour = 8f;

    [Header("Отладка")]
    [Tooltip("Ускорение для тестов (1 = обычная скорость)")]
    [SerializeField] private float _timeScale = 1f;
    [SerializeField] private bool _logEveryHour = true;

    [Header("Визуал")]
    [SerializeField] private Light _sun;
    [Tooltip("0% - восход, 25% - полдень, 50% - закат, 75% - полночь, 100% - восход")]
    [SerializeField] private Gradient _sunColor;
    [SerializeField] private float _maxSunIntensity = 1.2f;
    [SerializeField] private TMP_Text _clockText;

    private readonly GameClock _clock = new GameClock();

    public GameClock Clock => _clock;

    private void Awake()
    {
        _clock.Init(_dayMinutes * 60f, _nightMinutes * 60f,
                    _sunriseHour, _sunsetHour, _startHour);

        _clock.HourChanged += OnHourChanged;
        _clock.PhaseChanged += OnPhaseChanged;
        _clock.DayChanged += OnDayChanged;
    }

    private void Start()
    {
        Debug.Log($"[Time] Игра запущена. День {_clock.Day}, {_clock.TimeString}, сейчас: {PhaseName(_clock.Phase)}");
        ApplyVisuals();
    }

    private void OnDestroy()
    {
        _clock.HourChanged -= OnHourChanged;
        _clock.PhaseChanged -= OnPhaseChanged;
        _clock.DayChanged -= OnDayChanged;
    }

    private void Update()
    {
        _clock.Tick(Time.deltaTime * _timeScale);
        ApplyVisuals();
    }

    private void ApplyVisuals()
    {
        if (_sun != null)
        {
            // Угол солнца: 0° - восход, 90° - зенит, 180° - закат, 180..360° - под горизонтом.
            // Считаем от прогресса дня/ночи, поэтому солнце всегда встаёт в sunrise и садится в sunset.
            float angle = GetSunAngle();
            _sun.transform.rotation = Quaternion.Euler(angle, 170f, 0f);

            float height = Mathf.Sin(angle * Mathf.Deg2Rad); // >0 днём, <0 ночью
            float daylight = Mathf.Clamp01(height);

            _sun.intensity = daylight * _maxSunIntensity;
            if (_sunColor != null)
                _sun.color = _sunColor.Evaluate(angle / 360f);

            RenderSettings.ambientIntensity = Mathf.Lerp(0.15f, 1f, daylight);
        }

        if (_clockText != null)
            _clockText.text = $"День {_clock.Day}  {_clock.TimeString}";
    }

    private float GetSunAngle()
    {
        float dayHours = _clock.Sunset - _clock.Sunrise;
        float nightHours = 24f - dayHours;
        float h = _clock.Hours;

        if (_clock.IsDay)
            return (h - _clock.Sunrise) / dayHours * 180f;

        // ночь: от заката до восхода
        float sinceSunset = h >= _clock.Sunset ? h - _clock.Sunset : h + (24f - _clock.Sunset);
        return 180f + sinceSunset / nightHours * 180f;
    }

    private void OnHourChanged(int hour)
    {
        if (_logEveryHour)
            Debug.Log($"[Time] День {_clock.Day}, {hour:00}:00");
    }

    private void OnPhaseChanged(DayPhase phase)
        => Debug.Log($"[Time] Смена времени суток: наступил(а) {PhaseName(phase)} ({_clock.TimeString}, день {_clock.Day})");

    private void OnDayChanged(int day)
        => Debug.Log($"[Time] Наступили новые сутки: {day}");

    private static string PhaseName(DayPhase phase)
        => phase == DayPhase.Day ? "день" : "ночь";
}

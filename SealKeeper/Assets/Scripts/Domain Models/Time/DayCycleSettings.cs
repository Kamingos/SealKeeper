/// <summary>
/// Настройки суточного цикла: границы дня и длительность дня и ночи в реальных секундах.
/// День 21 мин, ночь 9 мин, восход в 05:00, закат в 22:00.
/// </summary>

namespace Assets.Scripts.Domain_Models.Time
{
    public sealed class DayCycleSettings
    {
        public float Sunrise { get; }
        public float Sunset { get; }
        public float DayRealSeconds { get; }
        public float NightRealSeconds { get; }

        public DayCycleSettings(float dayMinutes = 21f, float nightMinutes = 9f,
                                float sunrise = 5f, float sunset = 22f)
        {
            DayRealSeconds = dayMinutes * 60f;
            NightRealSeconds = nightMinutes * 60f;
            Sunrise = sunrise; Sunset = sunset;
        }
    }
}
/// <summary>
/// Продвигает игровое время с постоянной скоростью: 24 игровых часа
/// за CycleRealSeconds реальных секунд. При переходе через 24:00
/// увеличивает номер дня. IsDay возвращает true между восходом и закатом.
/// GetSunAngle и GetSunIntensity по времени суток вычисляют положение и яркость солнца.
/// </summary>

using Assets.Scripts.Domain_Models.Time;
using Unity.Mathematics;

namespace Assets.Scripts.Domain_Services.Time
{
    public class DayCycleService
    {
        private readonly DayCycleSettings _s;
        public DayCycleService(DayCycleSettings settings) => _s = settings;

        public bool IsDay(float hours) => hours >= _s.Sunrise && hours < _s.Sunset;

        public void Advance(GameTimeData time, float deltaSeconds)
        {
            float hoursPerSecond = 24f / _s.CycleRealSeconds;
            float hours = time.Hours + deltaSeconds * hoursPerSecond;

            while (hours >= 24f)
            {
                hours -= 24f;
                time.Day++;
            }
            time.Hours = hours;
        }

        public float GetSunAngle(float hours)
        {
            float dayLen = _s.Sunset - _s.Sunrise;
            if (IsDay(hours))
                return (hours - _s.Sunrise) / dayLen * 180f;

            float nightLen = 24f - dayLen;
            float sinceSunset = hours >= _s.Sunset ? hours - _s.Sunset : hours + 24f - _s.Sunset;
            return 180f + sinceSunset / nightLen * 180f;
        }

        public float GetSunIntensity(float hours)
            => math.max(0f, math.sin(math.radians(GetSunAngle(hours))));
    }
}
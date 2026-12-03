/// <summary>
/// Продвигает игровое время с постоянной скоростью: 24 игровых часа
/// за CycleRealSeconds реальных секунд. При переходе через 24:00
/// увеличивает номер дня. IsDay возвращает true между восходом и закатом.
/// </summary>

using Assets.Scripts.Domain_Models.Time;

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

        public string Format(GameTimeData time)
        {
            int h = (int)time.Hours;
            int m = (int)((time.Hours - h) * 60f);
            return $"День {time.Day}  {h:00}:{m:00}";
        }
    }
}
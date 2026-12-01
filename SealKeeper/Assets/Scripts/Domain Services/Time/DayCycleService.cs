/// <summary>
/// Продвигает игровое время и определяет день или ночь.
/// Advance делит время на отрезки по границам (закат, полночь, восход),
/// так как днём и ночью игровое время идёт с разной скоростью.
/// В полночь увеличивает номер дня и обнуляет часы.
/// IsDay возвращает true между восходом и закатом.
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
            //float remaining = deltaSeconds * time.Speed;
            float remaining = deltaSeconds;

            while (remaining > 0f)
            {
                bool day = IsDay(time.Hours);
                float speed = day
                    ? (_s.Sunset - _s.Sunrise) / _s.DayRealSeconds
                    : (24f - (_s.Sunset - _s.Sunrise)) / _s.NightRealSeconds;

                float boundary = day ? _s.Sunset : (time.Hours >= _s.Sunset ? 24f : _s.Sunrise);
                float toBoundary = (boundary - time.Hours) / speed;

                if (remaining < toBoundary)
                {
                    time.Hours += remaining * speed;
                    remaining = 0f;
                }
                else
                {
                    remaining -= toBoundary;
                    if (boundary >= 24f) { time.Day++; time.Hours = 0f; }
                    else time.Hours = boundary;
                }
            }
        }

        public string Format(GameTimeData time)
        {
            int h = (int)time.Hours;
            int m = (int)((time.Hours - h) * 60f);
            return $"День {time.Day}  {h:00}:{m:00}";
        }
    }
}
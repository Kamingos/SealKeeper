/// <summary>
/// Модель игрового времени: текущий час (0..24), номер дня.
/// Часы и день реактивные, поэтому подписчики получают уведомление
/// при каждом изменении.
/// </summary>

using System;
using R3;

namespace Assets.Scripts.Domain_Models.Time
{
    public class GameTimeData : IDisposable
    {
        private readonly ReactiveProperty<float> _hours;
        private readonly ReactiveProperty<int> _day = new(1);

        //public float Speed { get; set; } = 1f;

        public GameTimeData(float startHour = 8f) => _hours = new(startHour);

        public float Hours { get => _hours.Value; set => _hours.Value = value; }
        public int Day { get => _day.Value; set => _day.Value = value; }

        public Observable<float> OnHoursChanged => _hours;
        public Observable<int> OnDayChanged => _day;

        public void Dispose() { _hours.Dispose(); _day.Dispose(); }
    }
}
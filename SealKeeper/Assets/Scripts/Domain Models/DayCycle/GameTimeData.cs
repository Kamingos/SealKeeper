using System;
using R3;

namespace Assets.Scripts.Domain_Models.DayCycle
{
    public class GameTimeData : IDisposable
    {
        private readonly ReactiveProperty<float> _hours;   // 0..24
        private readonly ReactiveProperty<int> _day = new(1);

        public GameTimeData(float startHour = 8f) => _hours = new(startHour);

        public float Hours { get => _hours.Value; set => _hours.Value = value; }
        public int Day { get => _day.Value; set => _day.Value = value; }

        public Observable<float> OnHoursChanged => _hours;
        public Observable<int> OnDayChanged => _day;

        public void Dispose() { _hours.Dispose(); _day.Dispose(); }
    }
}
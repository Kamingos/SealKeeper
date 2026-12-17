using Assets.Scripts.Domain_Models.Time;
using Assets.Scripts.Domain_Services.Seal;
using Assets.Scripts.Domain_Services.Time;
using Assets.Scripts.Application.SealUseCase;
using R3;
using System;
using Zenject;

namespace Assets.Scripts.Application.Seal
{
    /// <summary>
    /// Уменьшает сытость и счастье со временем. Слушает общее игровое время (GameTimeData),
    /// считает, сколько игровых часов прошло с прошлого события, и вызывает доменные сервисы.
    /// Время идёт в игровых часах, поэтому скорость спада не зависит от cycleMinutes.
    /// Большие скачки времени (например, сон) обрабатываются шагами по 0.25 часа,
    /// чтобы день и ночь учитывались правильно.
    /// </summary>
    public sealed class SealDecayHandler : IInitializable, IDisposable
    {
        private const float MaxStepHours = 0.25f;

        private readonly GameTimeData _time;
        private readonly DayCycleService _dayCycle;
        private readonly SealSatietyService _satiety;
        private readonly SealHappyService _happy;
        private readonly SealHungerUseCase _hunger;
        private readonly CompositeDisposable _subscriptions = new();

        private float _lastTotalHours;

        public SealDecayHandler(
            GameTimeData time,
            DayCycleService dayCycle,
            SealSatietyService satiety,
            SealHappyService happy,
            SealHungerUseCase hunger)
        {
            _time = time;
            _dayCycle = dayCycle;
            _satiety = satiety;
            _happy = happy;
            _hunger = hunger;
        }

        public void Initialize()
        {
            _lastTotalHours = GetTotalHours();

            _time.OnHoursChanged
                .Subscribe(_ => OnTimeChanged())
                .AddTo(_subscriptions);
        }

        private void OnTimeChanged()
        {
            float total = GetTotalHours();
            float remaining = total - _lastTotalHours;

            if (remaining <= 0f)
            {
                _lastTotalHours = total;
                return;
            }

            float t = _lastTotalHours;
            while (remaining > 0f)
            {
                float step = remaining < MaxStepHours ? remaining : MaxStepHours;

                // День или ночь определяем по середине шага
                float hourOfDay = (t + step * 0.5f) % 24f;
                bool isNight = !_dayCycle.IsDay(hourOfDay);

                _hunger.ApplyHunger(step);
                _satiety.DecreaseSatiety(step, isNight);
                _happy.DecreaseHappy(step, isNight);

                t += step;
                remaining -= step;
            }

            _lastTotalHours = total;
        }

        // Номер дня начинается с 1, поэтому вычитаем единицу.
        private float GetTotalHours() => (_time.Day - 1) * 24f + _time.Hours;

        public void Dispose() => _subscriptions.Dispose();
    }
}

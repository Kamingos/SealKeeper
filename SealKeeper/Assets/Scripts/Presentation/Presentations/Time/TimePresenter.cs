/// <summary>
/// Связывает модель времени с отображением. Подписывается на изменение часов,
/// формирует строку «День N  ЧЧ:ММ» и передаёт её во View. Текст обновляется только
/// при смене игровой минуты (DistinctUntilChanged), а не каждый кадр.
/// Начальное значение приходит сразу при подписке.
/// </summary>

using Assets.Scripts.Domain_Models.Time;
using Assets.Scripts.Presentation.Views.Time;
using R3;
using System;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.Time
{
    public sealed class TimePresenter : IInitializable, IDisposable
    {
        private readonly TimeView _view;
        private readonly GameTimeData _time;
        private readonly CompositeDisposable _d = new();

        public TimePresenter(TimeView view, GameTimeData time)
        { _view = view; _time = time; }

        public void Initialize()
        {
            _time.OnHoursChanged
                .Select(h => (int)(h * 60f))
                .DistinctUntilChanged()
                .Subscribe(_ => _view.SetText(Format(_time.Day, _time.Hours)))
                .AddTo(_d);
        }

        private static string Format(int day, float hours)
        {
            int h = (int)hours;
            int m = (int)((hours - h) * 60f);
            return $"День {day}  {h:00}:{m:00}";
        }

        public void Dispose() => _d.Dispose();
    }
}
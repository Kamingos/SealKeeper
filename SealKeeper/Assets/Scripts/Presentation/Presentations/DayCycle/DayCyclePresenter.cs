using Assets.Scripts.Domain_Models.DayCycle;
using Assets.Scripts.Domain_Services.DayCycle;
using Assets.Scripts.Presentation.Views.DayCycle;
using R3;
using System;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.DayCycle
{
    public sealed class TimePresenter : IInitializable, IDisposable
    {
        private readonly TimeView _view;
        private readonly GameTimeData _time;
        private readonly DayCycleService _service;
        private readonly CompositeDisposable _d = new();

        public TimePresenter(TimeView view, GameTimeData time, DayCycleService service)
        { _view = view; _time = time; _service = service; }

        public void Initialize()
        {
            _time.OnHoursChanged
                .Subscribe(_ => _view.Text.text = _service.Format(_time))
                .AddTo(_d);
        }

        public void Dispose() => _d.Dispose();
    }
}
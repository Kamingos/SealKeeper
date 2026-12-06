/// <summary>
/// ƒвигает солнце по времени суток: подписан на часы игрового времени
/// и передаЄт угол и €ркость солнца во View.
/// </summary>

using System;
using Assets.Scripts.Domain_Models.Time;
using Assets.Scripts.Domain_Services.Time;
using Assets.Scripts.Presentation.Time;
using R3;
using Zenject;

namespace Assets.Scripts.Application.Time
{
    public sealed class SunUseCase : IInitializable, IDisposable
    {
        private readonly SunView _view;
        private readonly GameTimeData _time;
        private readonly DayCycleService _service;
        private readonly CompositeDisposable _d = new();

        public SunUseCase(SunView view, GameTimeData time, DayCycleService service)
        { _view = view; _time = time; _service = service; }

        public void Initialize()
        {
            _time.OnHoursChanged
                .Subscribe(h => _view.SetSun(_service.GetSunAngle(h), _service.GetSunIntensity(h)))
                .AddTo(_d);
        }

        public void Dispose() => _d.Dispose();
    }
}
using Assets.Scripts.Domain_Models.DayCycle;
using Assets.Scripts.Domain_Services.DayCycle;
using Zenject;

namespace Assets.Scripts.Application.DayCycle
{
    public sealed class TimeTicker : ITickable
    {
        private readonly GameTimeData _time;
        private readonly DayCycleService _service;

        public TimeTicker(GameTimeData time, DayCycleService service)
        { _time = time; _service = service; }

        public void Tick() => _service.Advance(_time, UnityEngine.Time.deltaTime);
    }
}
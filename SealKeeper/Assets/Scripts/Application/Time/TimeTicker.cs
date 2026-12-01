/// <summary>
/// Каждый кадр сообщает системе суток, сколько реального времени прошло,
/// чтобы игровое время шло вперёд.
/// </summary>

using Assets.Scripts.Domain_Models.Time;
using Assets.Scripts.Domain_Services.Time;
using Zenject;

namespace Assets.Scripts.Application.Time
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
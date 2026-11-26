using Assets.Scripts.Domain_Models.AI_Movement;
using Assets.Scripts.Domain_Services.AI_Movement;
using Zenject;

namespace Assets.Scripts.Application.AIMovementUseCase
{
    /// <summary>
    /// Раз в случайный интервал выбирает новую точку внутри области
    /// и записывает её в модель. Presenter получает изменение через реактивное свойство.
    /// </summary>
    public sealed class AIMovementUseCase : ITickable
    {
        private const float MinInterval = 0.5f, MaxInterval = 1.5f;

        private readonly MovementService _service;
        private readonly MovementStateData _state;
        private readonly WanderAreaModel _area;
        private float _timer;

        public AIMovementUseCase(MovementService service, MovementStateData state, WanderAreaModel area)
        { _service = service; _state = state; _area = area; }

        public void Tick()
        {
            if (_state.IsMoving) return;

            _timer -= UnityEngine.Time.deltaTime;
            if (_timer > 0f) return;

            _service.ChooseNextDestination(_state, _area);
        }

        public void NotifyMovementFinished()
        {
            _service.CompleteMovement(_state);
            _timer = UnityEngine.Random.Range(MinInterval, MaxInterval);
        }

    }
}
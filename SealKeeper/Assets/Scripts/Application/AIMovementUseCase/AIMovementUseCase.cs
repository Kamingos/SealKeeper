/// <summary>
/// Сценарий приложения для управления случайным перемещением тюленя.
/// Использует MovementService для выбора случайной цели внутри заданной области
/// и управления состоянием движения. Предоставляет методы начала
/// и завершения перемещения.
/// </summary>
using Assets.Scripts.Domain_Models.AI_Movement;
using Assets.Scripts.Domain_Services.AI_Movement;
using Zenject;
using Unity.Mathematics;

namespace Assets.Scripts.Application.AIMovementUseCase
{
    public class AIMovementUseCase
    {
        private readonly MovementService _service;
        private readonly MovementStateData _state;
        private readonly WanderAreaModel _area;

        [Inject]
        public AIMovementUseCase(MovementService service, MovementStateData state, WanderAreaModel area)
        { _service = service; _state = state; _area = area; }

        public float3 Start() => _service.ChooseNextDestination(_state, _area);
        public void Finish() => _service.MarkStopped(_state);
    }
}
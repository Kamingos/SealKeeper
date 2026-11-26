
using Assets.Scripts.Application.AIMovementUseCase;
using Assets.Scripts.Domain_Models.AI_Movement;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.AIMovement
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class AIMovementPresenter : MonoBehaviour
    {
        [SerializeField] private float _minPause = 0.5f;
        [SerializeField] private float _maxPause = 2f;
        [SerializeField] private int _maxAttempts = 5;
        [SerializeField] private float _sampleDistance = 1f;

        private AIMovementUseCase _useCase;
        private MovementStateData _state;
        private NavMeshAgent _agent;
        private NavMeshPath _path;

        private float _pauseTimer;
        private bool _waitingForPause;

        [Inject]
        public void Construct(
            AIMovementUseCase useCase,
            MovementStateData state)
        {
            _useCase = useCase;
            _state = state;
        }

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _path = new NavMeshPath();
        }

        private void Update()
        {
            if (_waitingForPause)
            {
                _pauseTimer -= Time.deltaTime;

                if (_pauseTimer <= 0f)
                    _waitingForPause = false;

                return;
            }

            if (_state.IsMoving)
            {
                if (HasReachedDestination())
                    FinishMovement();

                return;
            }

            TryStartMovement();
        }

        private void TryStartMovement()
        {
            if (!_agent.isOnNavMesh)
                return;

            for (int i = 0; i < _maxAttempts; i++)
            {
                var point = _useCase.Start();
                Vector3 destination = new Vector3(point.x, point.y, point.z);

                if (!NavMesh.SamplePosition(
                    destination,
                    out NavMeshHit hit,
                    _sampleDistance,
                    NavMesh.AllAreas))
                {
                    _useCase.Finish();
                    continue;
                }

                if (!_agent.CalculatePath(hit.position, _path) ||
                    _path.status != NavMeshPathStatus.PathComplete)
                {
                    _useCase.Finish();
                    continue;
                }

                if (_agent.SetPath(_path))
                    return;

                _useCase.Finish();
            }

            // Все попытки исчерпаны — повторим поиск через короткую паузу.
            _waitingForPause = true;
            _pauseTimer = _minPause;
        }

        private bool HasReachedDestination()
        {
            if (_agent.pathPending)
                return false;

            if (!_agent.hasPath)
                return true;

            return _agent.remainingDistance <=
                   _agent.stoppingDistance + 0.05f;
        }

        private void FinishMovement()
        {
            _useCase.Finish();

            _agent.ResetPath();

            _waitingForPause = true;
            _pauseTimer = Random.Range(_minPause, _maxPause);
        }
    }
}

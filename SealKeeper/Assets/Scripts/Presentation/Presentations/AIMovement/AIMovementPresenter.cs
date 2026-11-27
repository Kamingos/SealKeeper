using Assets.Scripts.Application.AIMovementUseCase;
using Assets.Scripts.Domain_Models.AI_Movement;
using Assets.Scripts.Presentation.Views.AIMovement;
using R3;
using System;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.AIMovement
{
    public sealed class AIMovementPresenter : IInitializable, ITickable, IDisposable
    {
        private readonly AIMovementView _view;
        private readonly MovementStateData _state;
        private readonly AIMovementUseCase _useCase;
        private readonly CompositeDisposable _disposables = new();
        private bool _isWaitingArrival;

        public AIMovementPresenter(AIMovementView view, MovementStateData state, AIMovementUseCase useCase)
        { _view = view; _state = state; _useCase = useCase; }

        public void Initialize()
        {
            _state.OnDestinationChanged
                .Skip(1)
                .Subscribe(p => OnDestinationChanged(p))
                .AddTo(_disposables);
        }

        private void OnDestinationChanged(Unity.Mathematics.float3 p)
        {
            if (_view.MoveTo(new Vector3(p.x, p.y, p.z)))
                _isWaitingArrival = true;
            else
                _useCase.NotifyMovementFinished();
        }

        public void Tick()
        {
            if (!_isWaitingArrival || !_view.HasReachedDestination()) return;
            _isWaitingArrival = false;
            _useCase.NotifyMovementFinished();
        }

        public void Dispose() => _disposables.Dispose();
    }
}
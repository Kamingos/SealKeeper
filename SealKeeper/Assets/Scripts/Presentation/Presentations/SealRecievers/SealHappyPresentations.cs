using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Presentation.Views.SealReciever.Realization;
using R3;
using System;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.SealRecievers
{
    /// <summary>
    /// Связывает View глажки (SealHappyReciver) со сценарием (SealHappyApplyUseCase).
    /// Реализует IInitializable, чтобы Zenject гарантированно создал презентер и
    /// подписался на событие касания.
    /// </summary>
    public class SealHappyPresentations : IInitializable, IDisposable
    {
        private readonly SealHappyReciver _view;
        private readonly SealHappyApplyUseCase _useCase;
        private readonly CompositeDisposable _subscriptions = new();

        [Inject]
        public SealHappyPresentations(SealHappyReciver view, SealHappyApplyUseCase useCase)
        {
            _view = view;
            _useCase = useCase;
        }

        public void Initialize()
        {
            _view.OnTriggerEnterEvent
                .Subscribe(x => _useCase.Execute(x))
                .AddTo(_subscriptions);
        }

        public void Dispose() => _subscriptions.Dispose();
    }
}

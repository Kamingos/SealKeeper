using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Presentation.Views.SealReciever.Realization;
using R3;
using System;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.SealRecievers
{
    /// <summary>Ловит «еда коснулась головы» из View и запускает сценарий кормления.</summary>
    public class SealFeedPresentations : IInitializable, IDisposable
    {
        private readonly SealSatietyReciver _view;
        private readonly SealFeedUseCase _useCase;
        private readonly CompositeDisposable _subscriptions = new();

        [Inject]
        public SealFeedPresentations(SealSatietyReciver view, SealFeedUseCase useCase)
        {
            _view = view;
            _useCase = useCase;
        }

        public void Initialize()
        {
            _view.OnFedEvent
                .Subscribe(_ => _useCase.Execute())
                .AddTo(_subscriptions);
        }

        public void Dispose() => _subscriptions.Dispose();
    }
}

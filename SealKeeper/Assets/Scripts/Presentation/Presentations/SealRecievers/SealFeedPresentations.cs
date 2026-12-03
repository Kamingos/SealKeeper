using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Presentation.Views.SealReciever.Realization;
using R3;
using System;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.SealRecievers
{
    /// <summary>Ловит «еда коснулась головы» из View и запускает сценарий кормления.</summary>
    public class SealFeedPresentations : IDisposable
    {
        private readonly IDisposable _subscription;

        [Inject]
        public SealFeedPresentations(SealSatietyReciver view, SealFeedUseCase useCase)
        {
            _subscription = view.OnFedEvent.Subscribe(_ => useCase.Execute());
        }

        public void Dispose() => _subscription.Dispose();
    }
}

using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Presentation.Views.SealIndicators;
using R3;
using System;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.SealIndicators
{
    /// <summary>Слушает изменение сытости в модели и обновляет шкалу.</summary>
    public class SatietyBarPresentations : IDisposable
    {
        private readonly IDisposable _subscription;

        [Inject]
        public SatietyBarPresentations(SealStateData data, SatietyBarView view)
        {
            // ReactiveProperty отдаёт текущее значение сразу при подписке,
            // поэтому шкала покажет правильное значение на старте.
            _subscription = data.OnSatietyChanged.Subscribe(view.SetValue);
        }

        public void Dispose() => _subscription.Dispose();
    }
}

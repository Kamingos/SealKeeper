using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Presentation.Views.SealReciever.Realization;
using R3;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.SealRecievers
{
    public class SealHappyPresentations
    {
        private SealHappyReciver _view;
        private SealHappyApplyUseCase _useCase;

        [Inject]
        public SealHappyPresentations(SealHappyReciver view, SealHappyApplyUseCase useCase)
        {
            _view = view;
            _useCase = useCase;

            _view.OnTriggerEnterEvent.Subscribe(x => _useCase.Execute(x));
        }
    }
}
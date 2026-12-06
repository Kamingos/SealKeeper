using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Presentation.Views.SealIndicators;
using R3;
using System;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.SealIndicators
{
    /// <summary>
    /// Связывает модель тюленя (<see cref="SealStateData"/>) с вьюшкой (<see cref="SealStateView"/>).
    /// При любом обновлении поля модели вызывает соответствующий SetValue-метод вьюшки.
    /// ReactiveProperty отдаёт текущее значение сразу при подписке, поэтому слайдеры
    /// получают корректное начальное состояние.
    /// </summary>
    public sealed class SealStatePresenter : IInitializable, IDisposable
    {
        private readonly SealStateData _model;
        private readonly SealStateView _view;
        private readonly CompositeDisposable _subscriptions = new();

        public SealStatePresenter(SealStateData model, SealStateView view)
        {
            _model = model;
            _view = view;
        }

        public void Initialize()
        {
            _model.OnHealthPointsChanged
                .Subscribe(v => _view.SetHealthPointsValue(v))
                .AddTo(_subscriptions);

            _model.OnHappyChanged
                .Subscribe(v => _view.SetHappyValue(v))
                .AddTo(_subscriptions);

            _model.OnSatietyChanged
                .Subscribe(v => _view.SetSatietyValue(v))
                .AddTo(_subscriptions);

            _model.OnLevelChanged
                .Subscribe(v => _view.SetLevelValue(v))
                .AddTo(_subscriptions);
        }

        public void Dispose() => _subscriptions.Dispose();
    }
}

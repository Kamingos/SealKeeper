/// <summary>
/// Регистрирует в контейнере Zenject:
/// настройки цикла, модель времени, сервис, View, Ticker и Presenter.
/// </summary>

using Assets.Scripts.Application.Time;
using Assets.Scripts.Domain_Models.Time;
using Assets.Scripts.Domain_Services.Time;
using Assets.Scripts.Presentation.Time;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Application_Root.Time
{
    public class TimeInstaller : MonoInstaller
    {
        [SerializeField] private TimeView timeView;
        [SerializeField] private SunView sunView;

        public override void InstallBindings()
        {
            var DayCycleSettings = new DayCycleSettings(15f, 4f, 23.2f);

            Container.Bind<DayCycleSettings>().FromInstance(DayCycleSettings).AsSingle();
            Container.BindInterfacesAndSelfTo<GameTimeData>().AsSingle();
            Container.Bind<DayCycleService>().AsSingle();

            Container.Bind<TimeView>().FromInstance(timeView);
            Container.BindInterfacesTo<TimeTicker>().AsSingle();
            Container.BindInterfacesTo<TimePresenter>().AsSingle();
            Container.Bind<SunView>().FromInstance(sunView).AsSingle();
            Container.BindInterfacesTo<SunUseCase>().AsSingle();
        }
    }
}
using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Presentation.Presentations.SealIndicators;
using Assets.Scripts.Presentation.Presentations.SealRecievers;
using Assets.Scripts.Presentation.Views.SealIndicators;
using Assets.Scripts.Presentation.Views.SealReciever.Realization;
using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    /// <summary>Связывает кормление: View на сцене, Presenters, UseCase.</summary>
    public class SealFeedInstaller : Installer<SealFeedInstaller>
    {
        public override void InstallBindings()
        {
            // View: ищем компоненты на сцене
            Container.Bind<SealSatietyReciver>().FromComponentInHierarchy().AsSingle();
            Container.Bind<SatietyBarView>().FromComponentInHierarchy().AsSingle();

            // Application
            Container.Bind<SealFeedUseCase>().AsSingle();

            // Presenters создаются сразу при старте сцены, чтобы подписки заработали
            Container.BindInterfacesAndSelfTo<SealFeedPresentations>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SatietyBarPresentations>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SealDebugPresentations>().AsSingle().NonLazy(); // временно: лог стадии и уровня
        }
    }
}
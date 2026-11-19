using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Presentation.Presentations.SealRecievers;
using Assets.Scripts.Presentation.Views.SealReciever.Realization;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    public class SealInstaller : MonoInstaller
    {
        [SerializeField] SealHappyReciver sealHappyReciver;

        public override void InstallBindings()
        {
            Container.Bind<SealStateData>().FromNew().AsSingle();

            Container.Bind<SealHappyReciver>()
                .FromInstance(sealHappyReciver)
                .AsSingle();

            Container.Bind<SealHappyApplyUseCase>().FromNew().AsSingle();

            Container.Bind<SealHappyPresentations>().FromNew();
        }
    }
}

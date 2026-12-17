
using Assets.Scripts.Application.AIMovementUseCase;
using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Presentation.SealReciever.Realization;
using Assets.Scripts.Domain_Models.GameData;
using UnityEngine;
using Zenject;
using Assets.Scripts.Application.Seal;

namespace Assets.Scripts.Application_Root.Seal
{
    public class SealInstaller : MonoInstaller
    {
        [SerializeField] private SealHappyReciver sealHappyReciver;
        [SerializeField] private SealSatietyReciver SealSatietyReciver;


        public override void InstallBindings()
        {
            // Существующая механика счастья
            Container.BindInterfacesAndSelfTo<SealStateData>().AsSingle();

            Container.BindInterfacesAndSelfTo<GameData>()
                .AsSingle();

            Container.BindInterfacesAndSelfTo<SealHungerUseCase>()
                .AsSingle()
                .NonLazy();

            Container.BindInterfacesAndSelfTo<GameRatingUseCase>()
                .AsSingle()
                .NonLazy();

            Container.BindInterfacesAndSelfTo<GameDaysUseCase>()
                .AsSingle()
                .NonLazy();



            Container.Bind<SealHappyReciver>()
                .FromInstance(sealHappyReciver)
                .AsSingle();

            Container.Bind<SealSatietyReciver>()
                .FromInstance(SealSatietyReciver)
                .AsSingle();

            Container.BindInterfacesTo<SealDecayHandler>().AsSingle();
        }
    }
}

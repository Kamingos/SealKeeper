
using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Application.AIMovementUseCase;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Models.AI_Movement;
using Assets.Scripts.Domain_Services.AI_Movement;
using Assets.Scripts.Presentation.Presentations.SealRecievers;
using Assets.Scripts.Presentation.Presentations.AIMovement;
using Assets.Scripts.Presentation.Views.SealReciever.Realization;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    public class SealInstaller : MonoInstaller
    {
        [SerializeField] private SealHappyReciver sealHappyReciver;
        [SerializeField] private ConvexPolygonArea wanderArea;

        public override void InstallBindings()
        {
            // Существующая механика счастья
            Container.Bind<SealStateData>().AsSingle();

            Container.Bind<SealHappyReciver>()
                .FromInstance(sealHappyReciver)
                .AsSingle();

            Container.Bind<SealHappyApplyUseCase>().AsSingle();

            Container.Bind<SealHappyPresentations>().AsSingle();

            // Новая система перемещения
            Container.Bind<MovementStateData>().AsSingle();

            Container.Bind<MovementService>().AsSingle();

            Container.Bind<WanderAreaModel>()
                .FromMethod(_ => new WanderAreaModel(wanderArea.GetCorners()))
                .AsSingle();

            Container.Bind<AIMovementUseCase>().AsSingle();

            Container.Bind<AIMovementPresenter>()
                .FromComponentInHierarchy()
                .AsSingle();
        }
    }
}

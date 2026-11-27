using Assets.Scripts.Application.AIMovementUseCase;
using Assets.Scripts.Domain_Models.AI_Movement;
using Assets.Scripts.Domain_Services.AI_Movement;
using Assets.Scripts.Presentation.Presentations.AIMovement;
using Assets.Scripts.Presentation.Views.AIMovement;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Application_Root.AIMovement
{
    public class AIMovementInstaller : MonoInstaller
    {
        [SerializeField] private AIMovementView movementView;
        [SerializeField] private WanderAreaView wanderArea;

        public override void InstallBindings()
        {
            Container.Bind<MovementStateData>().AsSingle();
            Container.Bind<MovementService>().AsSingle();
            Container.Bind<WanderAreaModel>()
                .FromMethod(_ => new WanderAreaModel(wanderArea.GetCorners()))
                .AsSingle();

            Container.Bind<AIMovementView>().FromInstance(movementView).AsSingle();
            Container.BindInterfacesAndSelfTo<AIMovementUseCase>().AsSingle();
            Container.BindInterfacesTo<AIMovementPresenter>().AsSingle();

        }

    }
}
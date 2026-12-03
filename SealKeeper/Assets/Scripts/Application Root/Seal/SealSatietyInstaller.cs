using Assets.Scripts.Application.SealUseCase;
using Assets.Scripts.Domain_Configs.Seal;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Services.Seal;
using Assets.Scripts.Presentation.Presentations.SealRecievers;
using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    /// <summary>Сервис сытости и сценарий кормления.</summary>
    public class SealSatietyInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<SealSatietyService>()
                .FromMethod(ctx => new SealSatietyService(
                    ctx.Container.Resolve<SealStateData>(),
                    ctx.Container.ResolveId<SealStageConfig>(SealStage.Belek),
                    ctx.Container.ResolveId<SealStageConfig>(SealStage.Kumutkan),
                    ctx.Container.ResolveId<SealStageConfig>(SealStage.Serka),
                    ctx.Container.ResolveId<SealStageConfig>(SealStage.Adult)))
                .AsSingle();

            // Сценарий кормления и его презентер (подписка на событие еды).
            Container.Bind<SealFeedUseCase>().AsSingle();
            Container.BindInterfacesTo<SealFeedPresentations>().AsSingle();
        }
    }
}

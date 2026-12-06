using Assets.Scripts.Domain_Configs.Seal;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Services.Seal;
using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    /// <summary>Сервис уровня.</summary>
    public class SealLevelInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<SealLevelService>()
                .FromMethod(ctx => new SealLevelService(
                    ctx.Container.Resolve<SealStateData>(),
                    ctx.Container.Resolve<SealStageService>(),
                    ctx.Container.ResolveId<SealStageConfig>(SealStage.Belek),
                    ctx.Container.ResolveId<SealStageConfig>(SealStage.Kumutkan),
                    ctx.Container.ResolveId<SealStageConfig>(SealStage.Serka),
                    ctx.Container.ResolveId<SealStageConfig>(SealStage.Adult)))
                .AsSingle();
        }
    }
}
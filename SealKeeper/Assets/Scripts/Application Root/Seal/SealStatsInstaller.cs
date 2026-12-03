using Assets.Scripts.Domain_Configs.Seal;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Services.Seal;
using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    /// <summary>
    /// Создаёт конфиги стадий (один шаблон — четыре объекта) и регистрирует доменные сервисы.
    /// </summary>
    public class SealStatsInstaller : Installer<SealStatsInstaller>
    {
        public override void InstallBindings()
        {
            // Если SealStateData уже регистрируется в другом инсталлере — удалите эту строку.
            Container.Bind<SealStateData>().AsSingle();

            //                                         кормл.: очки / сытость%   игра: очки / счастье%   день: очки
            var belek    = new SealStageConfig(SealStage.Belek,    10f, 10f,  10f, 10f,  5f);
            var kumutkan = new SealStageConfig(SealStage.Kumutkan, 5f, 5f,  7f, 7f,  6f);
            var serka    = new SealStageConfig(SealStage.Serka,    5f, 5f,  5f, 5f, 10f);
            // Значения взрослой стадии — заглушка
            var adult    = new SealStageConfig(SealStage.Adult,     8f,  8f,   8f,  8f, 12f);

            Container.Bind<SealStageService>().AsSingle();

            Container.Bind<SealSatietyService>()
                .FromMethod(ctx => new SealSatietyService(
                    ctx.Container.Resolve<SealStateData>(), belek, kumutkan, serka, adult))
                .AsSingle();

            Container.Bind<SealHappyService>()
                .FromMethod(ctx => new SealHappyService(
                    ctx.Container.Resolve<SealStateData>(), belek, kumutkan, serka, adult))
                .AsSingle();

            Container.Bind<SealLevelService>()
                .FromMethod(ctx => new SealLevelService(
                    ctx.Container.Resolve<SealStateData>(),
                    ctx.Container.Resolve<SealStageService>(),
                    belek, kumutkan, serka, adult))
                .AsSingle();
        }
    }
}

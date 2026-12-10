using Assets.Scripts.Domain_Configs.Seal;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Services.Seal;
using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    /// <summary>
    /// Общие вещи для всех сервисов тюленя: состояние, конфиги стадий, сервис стадий.
    /// </summary>
    public class SealStatsInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            // Порядок аргументов:
            // стадия,
            // кормление: очки уровня, сытость%,
            // игра: очки уровня, счастье%,
            // день: очки уровня,
            // спад за игровой час: сытость, счастье,
            // ночная нижняя граница: сытость, счастье
            var belek = new SealStageConfig(SealStage.Belek,
                10f, 10f, 10f, 10f, 5f,
                5f, 3f,
                25f, 10f);
            var kumutkan = new SealStageConfig(SealStage.Kumutkan,
                5f, 5f, 7f, 7f, 6f,
                6f, 2.5f,
                25f, 10f);
            var serka = new SealStageConfig(SealStage.Serka,
                5f, 5f, 5f, 5f, 10f,
                7f, 2f,
                25f, 15f);
            // Значения взрослой стадии — заглушка
            var adult = new SealStageConfig(SealStage.Adult,
                8f, 8f, 8f, 8f, 12f,
                8f, 1.5f,
                25f, 15f);

            Container.BindInstance(belek).WithId(SealStage.Belek);
            Container.BindInstance(kumutkan).WithId(SealStage.Kumutkan);
            Container.BindInstance(serka).WithId(SealStage.Serka);
            Container.BindInstance(adult).WithId(SealStage.Adult);

            Container.Bind<SealStageService>().AsSingle();
        }
    }
}
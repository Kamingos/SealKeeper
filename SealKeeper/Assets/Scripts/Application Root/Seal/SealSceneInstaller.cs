using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    /// <summary>
    /// Добавьте этот компонент в Mono Installers у Scene Context.
    /// Если у вас уже есть MonoInstaller — просто скопируйте две строки из него.
    /// </summary>
    public class SealSceneInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            SealStatsInstaller.Install(Container);
            SealFeedInstaller.Install(Container);
        }
    }
}

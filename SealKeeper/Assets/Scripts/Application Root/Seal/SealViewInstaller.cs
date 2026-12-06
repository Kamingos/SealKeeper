using Assets.Scripts.Application.Seal;
using Assets.Scripts.Presentation.SealIndicators;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Application_Root.Seal
{
    /// <summary>
    /// Регистрирует вьюшку показателей тюленя (<see cref="SealStateView"/>)
    /// и её презентер (<see cref="SealStatePresenter"/>).
    /// Модель <c>SealStateData</c> уже забинжена в SealInstaller.
    /// </summary>
    public class SealViewInstaller : MonoInstaller
    {
        [SerializeField] private SealStateView sealStateView;

        public override void InstallBindings()
        {
            Container.Bind<SealStateView>()
                .FromInstance(sealStateView)
                .AsSingle();

            Container.BindInterfacesTo<SealStatePresenter>().AsSingle();
        }
    }
}

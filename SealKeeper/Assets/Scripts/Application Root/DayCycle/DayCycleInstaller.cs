using Assets.Scripts.Application.DayCycle;
using Assets.Scripts.Domain_Models.DayCycle;
using Assets.Scripts.Domain_Services.DayCycle;
using Assets.Scripts.Presentation.Presentations.DayCycle;
using Assets.Scripts.Presentation.Views.DayCycle;
using System.ComponentModel;
using UnityEditor;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Application_Root.DayCycle
{
    public class TimeInstaller : MonoInstaller
    {
        [SerializeField] private TimeView timeView;

        public override void InstallBindings()
        {
            Container.Bind<DayCycleSettings>().AsSingle();
            Container.Bind<GameTimeData>().AsSingle();
            Container.Bind<DayCycleService>().AsSingle();

            Container.Bind<TimeView>().FromInstance(timeView);
            Container.BindInterfacesTo<TimeTicker>().AsSingle();
            Container.BindInterfacesTo<TimePresenter>().AsSingle();
        }
    }
}
using Assets.Scripts.Presentation.Views.SealApplyer;
using UnityEngine;
using Zenject;

public class HappyApplyerInstaller : MonoInstaller
{
    [Range(0f,1f)]
    [SerializeField] float happyApplyValue;
    public override void InstallBindings()
    {
        
    }
}
using Assets.Scripts.Domain_Models.Seal;
using R3;
using System;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Presentation.Presentations.SealIndicators
{
    /// <summary>
    /// Временный вывод стадии и уровня тюленя в консоль.
    /// Чтобы убрать: удалите этот файл и строку с ним в SealFeedInstaller.
    /// </summary>
    public class SealDebugPresentations : IDisposable
    {
        private readonly CompositeDisposable _subscriptions = new();

        [Inject]
        public SealDebugPresentations(SealStateData data)
        {
            _subscriptions.Add(data.OnLevelChanged.Subscribe(level =>
                Debug.Log($"[Seal] Уровень: {level} / {SealStateData.MaxLevel}")));

            _subscriptions.Add(data.OnStageChanged.Subscribe(stage =>
                Debug.Log($"[Seal] Стадия: {stage}")));

            _subscriptions.Add(data.OnReadyForReleaseChanged.Subscribe(ready =>
                Debug.Log($"[Seal] Готов к выпуску: {ready}")));
        }

        public void Dispose() => _subscriptions.Dispose();
    }
}
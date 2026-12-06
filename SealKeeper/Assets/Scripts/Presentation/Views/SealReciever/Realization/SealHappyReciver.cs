using UnityEngine;
using R3;
using Assets.Scripts.Presentation.Views.SealReciever.Interfaces;

namespace Assets.Scripts.Presentation.Views.SealReciever.Realization
{
    public class SealHappyReciver : MonoBehaviour, IHappyReciever
    {
        // Создаём сразу, а не в Awake: Presenter может подписаться раньше, чем сработает Awake.
        private readonly Subject<float> _onTriggerEnter = new();

        public Observable<float> OnTriggerEnterEvent => _onTriggerEnter;

        public void Execute(float value)
        {
            Debug.Log($"[SealHappyReciver]: {gameObject.name} has {value} value");
            _onTriggerEnter.OnNext(value);
        }

        private void OnDestroy()
        {
            _onTriggerEnter.Dispose();
        }
    }
}

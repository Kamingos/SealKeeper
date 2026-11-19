using UnityEngine;
using R3;
using Assets.Scripts.Presentation.Views.SealReciever.Interfaces;

namespace Assets.Scripts.Presentation.Views.SealReciever.Realization
{
    public class SealHappyReciver : MonoBehaviour, IHappyReciever
    {
        private Subject<float> OnTriggerEnter;

        public Observable<float> OnTriggerEnterEvent => OnTriggerEnter;

        public void Execute(float value)
        {
            Debug.Log($"[SealHappyReciver]: {gameObject.name} has {value.ToString()} value");
            OnTriggerEnter.OnNext(value);
        }

        void Awake()
        {
            OnTriggerEnter = new();
        }

        private void OnDestroy()
        {
            OnTriggerEnter.Dispose();
        }
    }
}

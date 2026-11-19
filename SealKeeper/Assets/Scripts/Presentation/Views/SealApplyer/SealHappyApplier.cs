

using Assets.Scripts.Presentation.Views.SealReciever.Interfaces;
using R3;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Presentation.Views.SealApplyer
{
    [RequireComponent(typeof(Collider))]
    public class SealHappyApplier : MonoBehaviour
    {
        float _happyAddValue = 0.1f;

        public void Init(float happyAddValue)
        {
            _happyAddValue = happyAddValue;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IHappyReciever happyReciever))
            {
                happyReciever.Execute(_happyAddValue);
            }
        }
    }
}

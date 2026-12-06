

using Assets.Scripts.Presentation.SealReciever.Interfaces;
using R3;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Presentation.SealApplyer
{
    [RequireComponent(typeof(Collider))]
    public class SealHappyApplier : MonoBehaviour
    {
        public float happyAddValue = 5f;

        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IHappyReciever happyReciever))
            {
                happyReciever.Execute(happyAddValue);
            }
        }
    }
}

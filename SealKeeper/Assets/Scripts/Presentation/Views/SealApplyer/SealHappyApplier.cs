

using Assets.Scripts.Presentation.Views.SealReciever.Interfaces;
using R3;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Presentation.Views.SealApplyer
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

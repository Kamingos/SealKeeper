using System;
using R3;
using Unity.Mathematics;

namespace Assets.Scripts.Domain_Models.AI_Movement
{
    public class MovementStateData : IDisposable
    {
        private readonly ReactiveProperty<bool> _isMoving = new(false);
        private readonly ReactiveProperty<float3> _destination = new(float3.zero);

        public bool IsMoving { get => _isMoving.Value; set => _isMoving.Value = value; }
        public float3 Destination { get => _destination.Value; set => _destination.Value = value; }

        public Observable<bool> OnIsMovingChanged => _isMoving;
        public Observable<float3> OnDestinationChanged => _destination;

        public void Dispose() { _isMoving.Dispose(); _destination.Dispose(); }
    }
}
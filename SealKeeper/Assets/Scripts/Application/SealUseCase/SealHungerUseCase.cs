using System;
using R3;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Models.Time;
using Assets.Scripts.Domain_Models.GameData;

namespace Assets.Scripts.Application.SealUseCase
{
    public sealed class SealHungerUseCase : IDisposable
    {
        private readonly SealStateData _seal;
        private readonly IDisposable _health;

        public SealHungerUseCase(SealStateData seal)
        {
            _seal = seal;
            _health = seal.OnHealthPointsChanged.Subscribe(hp =>
            {
                if (hp <= 30f && !seal.IsReadyForRelease)
                    seal.HasLeft = true;
            });
        }

        public void ApplyHunger(float hours)
        {
            if (hours <= 0 || _seal.HasLeft || _seal.IsReadyForRelease || _seal.Satiety > 0)
                return;
            _seal.HealthPoits -= 5f * hours;
        }

        public void Dispose() => _health.Dispose();
    }
}

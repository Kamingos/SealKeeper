using R3;
using System;
using System.Diagnostics;

namespace Assets.Scripts.Domain_Models.Seal
{
    [Serializable]
    public class SealStateData
    {
        private ReactiveProperty<float> _hp; // 0..1; 
        private ReactiveProperty<float> _happy; // 0..1
        private ReactiveProperty<float> _satiety; // 0..1

        public float HealthPoits
        {
            get => _hp.Value;
            set
            {
                if (value < 0) _hp.Value = 0;

                if (value > 1) _hp.Value = 1;

                _hp.Value = value;
            }
        }

        public float Happy
        {
            get => _happy.Value;
            set
            {
                if (value < 0) _happy.Value = 0;

                if (value > 1) _happy.Value = 1;

                _happy.Value = value;
            }
        }

        public float Satiety
        {
            get => _satiety.Value;
            set
            {
                if (value < 0) _satiety.Value = 0;

                if (value > 1) _satiety.Value = 1;

                _satiety.Value = value;
            }
        }

        public Observable<float> OnHealthPointsChanged => _hp;
        public Observable<float> OnHappyChanged => _happy;
        public Observable<float> OnSatietyChanged => _satiety;
    }
}
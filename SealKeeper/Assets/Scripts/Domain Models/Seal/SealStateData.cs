using R3;
using System;

namespace Assets.Scripts.Domain_Models.Seal
{
    [Serializable]
    public class SealStateData : IDisposable
    {

        // ---------- События ----------

        public Observable<float> OnHealthPointsChanged => _hp;
        public Observable<float> OnHappyChanged => _happy;
        public Observable<float> OnSatietyChanged => _satiety;
        public Observable<float> OnHappyPercentChanged => _happy;
        public Observable<float> OnSatietyPercentChanged => _satiety;
        public Observable<float> OnLevelChanged => _level;
        public Observable<SealStage> OnStageChanged => _stage;
        public Observable<bool> OnReadyForReleaseChanged => _isReadyForRelease;
        public Observable<bool> OnHasLeftChanged => _hasLeft;

        // ---

        public const float MaxLevel = 100f;
        public const float MaxValue = 100f;

        private readonly ReactiveProperty<float> _hp = new(100f);        // 0..MaxValue
        private readonly ReactiveProperty<float> _happy = new(50f);      // 0..MaxValue
        private readonly ReactiveProperty<float> _satiety = new(50f);    // 0..MaxValue
        private readonly ReactiveProperty<float> _level = new(0f);       // 0..MaxLevel (очки уровня, 1 очко = 1%)
        private readonly ReactiveProperty<SealStage> _stage = new(SealStage.Belek);
        private readonly ReactiveProperty<bool> _isReadyForRelease = new(false);
        private readonly ReactiveProperty<bool> _hasLeft = new(false);

        // ---------- Значения ----------

        public float HealthPoits
        {
            get => _hp.Value;
            set => _hp.Value = Clamp(value, 0f, MaxValue);
        }

        public float Happy
        {
            get => _happy.Value;
            set => _happy.Value = Clamp(value, 0f, MaxValue);
        }

        public float Satiety
        {
            get => _satiety.Value;
            set => _satiety.Value = Clamp(value, 0f, MaxValue);
        }

        /// <summary>Очки уровня внутри текущей стадии: 0..100.</summary>
        public float Level
        {
            get => _level.Value;
            set => _level.Value = Clamp(value, 0f, MaxLevel);
        }

        public SealStage Stage
        {
            get => _stage.Value;
            set => _stage.Value = value;
        }

        /// <summary>Взрослый тюлень достиг 100 очков: здоров и пора выпускать на волю.</summary>
        public bool IsReadyForRelease
        {
            get => _isReadyForRelease.Value;
            set => _isReadyForRelease.Value = value;
        }

        public bool HasLeft
        {
            get => _hasLeft.Value;
            set => _hasLeft.Value = value;
        }

        // ---------- Значения уже в процентах (0..100) ----------

        public float HappyPercent => Happy;
        public float SatietyPercent => Satiety;

        public void Dispose()
        {
            _hp.Dispose();
            _happy.Dispose();
            _satiety.Dispose();
            _level.Dispose();
            _stage.Dispose();
            _isReadyForRelease.Dispose();
            _hasLeft.Dispose();
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}

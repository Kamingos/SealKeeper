using Assets.Scripts.Domain_Models.Seal;
using System;

namespace Assets.Scripts.Domain_Configs.Seal
{
    /// <summary>
    /// Шаблон конфига одной стадии. На его основе создаётся по объекту на каждую стадию
    /// (значения заполняются в SealStatsInstaller).
    /// Все значения — неотрицательные. «Проценты» задаются в 0..100, очки уровня тоже 0..100,
    /// то есть 1 очко уровня = 1% шкалы роста.
    /// </summary>
    public sealed class SealStageConfig
    {
        public SealStage Stage { get; }

        // Кормление
        public float FeedLevelPoints { get; }      // сколько очков уровня даёт кормление
        public float FeedSatietyPercent { get; }   // на сколько процентов растёт сытость

        // Игра
        public float PlayLevelPoints { get; }      // сколько очков уровня даёт игра
        public float PlayHappyPercent { get; }     // на сколько процентов растёт счастье

        // Прошедший день
        public float DayLevelPoints { get; }       // очки уровня за каждый прошедший день

        public SealStageConfig(
            SealStage stage,
            float feedLevelPoints,
            float feedSatietyPercent,
            float playLevelPoints,
            float playHappyPercent,
            float dayLevelPoints)
        {
            ThrowIfNegative(feedLevelPoints, nameof(feedLevelPoints));
            ThrowIfNegative(feedSatietyPercent, nameof(feedSatietyPercent));
            ThrowIfNegative(playLevelPoints, nameof(playLevelPoints));
            ThrowIfNegative(playHappyPercent, nameof(playHappyPercent));
            ThrowIfNegative(dayLevelPoints, nameof(dayLevelPoints));

            Stage = stage;
            FeedLevelPoints = feedLevelPoints;
            FeedSatietyPercent = feedSatietyPercent;
            PlayLevelPoints = playLevelPoints;
            PlayHappyPercent = playHappyPercent;
            DayLevelPoints = dayLevelPoints;
        }

        private static void ThrowIfNegative(float value, string name)
        {
            if (value < 0f)
                throw new ArgumentOutOfRangeException(name, "Значение конфига не может быть отрицательным.");
        }
    }
}
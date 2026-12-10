using Assets.Scripts.Domain_Models.Seal;
using System;

namespace Assets.Scripts.Domain_Configs.Seal
{
    /// <summary>
    /// Шаблон конфига одной стадии. На его основе создаётся по объекту на каждую стадию.
    /// Все значения неотрицательные. Проценты и очки задаются в 0..100 (1 очко уровня = 1%).
    /// Время в конфиге измеряется в ИГРОВЫХ часах, поэтому скорость спада не зависит
    /// от длительности суток (cycleMinutes).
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

        // Спад со временем
        public float SatietyDecayPerHour { get; }  // на сколько падает сытость за игровой час
        public float HappyDecayPerHour { get; }    // на сколько падает счастье за игровой час
        public float NightSatietyFloor { get; }    // ниже этого значения ночью сытость не падает
        public float NightHappyFloor { get; }      // ниже этого значения ночью счастье не падает

        public SealStageConfig(
            SealStage stage,
            float feedLevelPoints,
            float feedSatietyPercent,
            float playLevelPoints,
            float playHappyPercent,
            float dayLevelPoints,
            float satietyDecayPerHour,
            float happyDecayPerHour,
            float nightSatietyFloor,
            float nightHappyFloor)
        {
            ThrowIfNegative(feedLevelPoints, nameof(feedLevelPoints));
            ThrowIfNegative(feedSatietyPercent, nameof(feedSatietyPercent));
            ThrowIfNegative(playLevelPoints, nameof(playLevelPoints));
            ThrowIfNegative(playHappyPercent, nameof(playHappyPercent));
            ThrowIfNegative(dayLevelPoints, nameof(dayLevelPoints));
            ThrowIfNegative(satietyDecayPerHour, nameof(satietyDecayPerHour));
            ThrowIfNegative(happyDecayPerHour, nameof(happyDecayPerHour));
            ThrowIfNegative(nightSatietyFloor, nameof(nightSatietyFloor));
            ThrowIfNegative(nightHappyFloor, nameof(nightHappyFloor));

            if (nightSatietyFloor > SealStateData.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(nightSatietyFloor), "Нижняя граница выше максимума.");
            if (nightHappyFloor > SealStateData.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(nightHappyFloor), "Нижняя граница выше максимума.");

            Stage = stage;
            FeedLevelPoints = feedLevelPoints;
            FeedSatietyPercent = feedSatietyPercent;
            PlayLevelPoints = playLevelPoints;
            PlayHappyPercent = playHappyPercent;
            DayLevelPoints = dayLevelPoints;
            SatietyDecayPerHour = satietyDecayPerHour;
            HappyDecayPerHour = happyDecayPerHour;
            NightSatietyFloor = nightSatietyFloor;
            NightHappyFloor = nightHappyFloor;
        }

        private static void ThrowIfNegative(float value, string name)
        {
            if (value < 0f)
                throw new ArgumentOutOfRangeException(name, "Значение конфига не может быть отрицательным.");
        }
    }
}
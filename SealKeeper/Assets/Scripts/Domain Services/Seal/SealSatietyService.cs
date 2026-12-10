using Assets.Scripts.Domain_Configs.Seal;
using Assets.Scripts.Domain_Models.Seal;
using System;

namespace Assets.Scripts.Domain_Services.Seal
{
    /// <summary>Сытость тюленя. Значения прибавок и спада берутся из конфига текущей стадии.</summary>
    public sealed class SealSatietyService
    {
        private readonly SealStateData _data;
        private readonly StageConfigSet _configs;

        public SealSatietyService(
            SealStateData data,
            SealStageConfig belek,
            SealStageConfig kumutkan,
            SealStageConfig serka,
            SealStageConfig adult)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _configs = new StageConfigSet(belek, kumutkan, serka, adult);
        }

        public void AddSatiety()
        {
            _data.Satiety += _configs.Get(_data.Stage).FeedSatietyPercent;
        }

        /// <param name="gameHours">Сколько игровых часов прошло.</param>
        /// <param name="isNight">Ночью сытость не падает ниже NightSatietyFloor.</param>
        public void DecreaseSatiety(float gameHours, bool isNight)
        {
            if (gameHours <= 0f) return;

            var config = _configs.Get(_data.Stage);
            float floor = isNight ? config.NightSatietyFloor : 0f;

            _data.Satiety = StatDecay.Apply(_data.Satiety, config.SatietyDecayPerHour * gameHours, floor);
        }
    }
}

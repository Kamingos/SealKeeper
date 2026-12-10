using Assets.Scripts.Domain_Configs.Seal;
using Assets.Scripts.Domain_Models.Seal;
using System;

namespace Assets.Scripts.Domain_Services.Seal
{
    /// <summary>Счастье тюленя. Значения прибавок и спада берутся из конфига текущей стадии.</summary>
    public sealed class SealHappyService
    {
        private readonly SealStateData _data;
        private readonly StageConfigSet _configs;

        public SealHappyService(
            SealStateData data,
            SealStageConfig belek,
            SealStageConfig kumutkan,
            SealStageConfig serka,
            SealStageConfig adult)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _configs = new StageConfigSet(belek, kumutkan, serka, adult);
        }

        public void AddHappy()
        {
            _data.Happy += _configs.Get(_data.Stage).PlayHappyPercent;
        }

        /// <param name="gameHours">Сколько игровых часов прошло.</param>
        /// <param name="isNight">Ночью счастье не падает ниже NightHappyFloor.</param>
        public void DecreaseHappy(float gameHours, bool isNight)
        {
            if (gameHours <= 0f) return;

            var config = _configs.Get(_data.Stage);
            float floor = isNight ? config.NightHappyFloor : 0f;

            _data.Happy = StatDecay.Apply(_data.Happy, config.HappyDecayPerHour * gameHours, floor);
        }
    }
}
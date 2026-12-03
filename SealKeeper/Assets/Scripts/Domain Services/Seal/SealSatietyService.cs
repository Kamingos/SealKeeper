using Assets.Scripts.Domain_Configs.Seal;
using Assets.Scripts.Domain_Models.Seal;
using System;

namespace Assets.Scripts.Domain_Services.Seal
{
    /// <summary>Сытость тюленя. Прибавка берётся из конфига текущей стадии.</summary>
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
            _data.Satiety += _configs.Get(_data.Stage).FeedSatietyPercent / 100f;
        }
    }
}

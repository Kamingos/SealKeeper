using Assets.Scripts.Domain_Configs.Seal;
using Assets.Scripts.Domain_Models.Seal;
using System;

namespace Assets.Scripts.Domain_Services.Seal
{
    /// <summary>Очки уровня (0..100). Прибавки берутся из конфига текущей стадии.</summary>
    public sealed class SealLevelService
    {
        private readonly SealStateData _data;
        private readonly SealStageService _stageService;
        private readonly StageConfigSet _configs;

        public SealLevelService(
            SealStateData data,
            SealStageService stageService,
            SealStageConfig belek,
            SealStageConfig kumutkan,
            SealStageConfig serka,
            SealStageConfig adult)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _stageService = stageService ?? throw new ArgumentNullException(nameof(stageService));
            _configs = new StageConfigSet(belek, kumutkan, serka, adult);
        }

        public void AddFeedValueToScore() => AddLevelPoints(_configs.Get(_data.Stage).FeedLevelPoints);
        public void AddPlayValueToScore() => AddLevelPoints(_configs.Get(_data.Stage).PlayLevelPoints);
        public void AddDayValueToScore() => AddLevelPoints(_configs.Get(_data.Stage).DayLevelPoints);

        private void AddLevelPoints(float points)
        {
            if (points <= 0f || _data.HasLeft || _data.IsReadyForRelease)
                return;

            float newLevel = _data.Level + points;

            if (newLevel < SealStateData.MaxLevel)
            {
                _data.Level = newLevel;
                return;
            }

            // Шкала заполнена. Остаток не переносим: на новой стадии уровень = 0.
            // На последней стадии уровень остаётся на 100.
            _data.Level = _stageService.IsFinalStage ? SealStateData.MaxLevel : 0f;
            _stageService.CompleteStage();
        }
    }
}
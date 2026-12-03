using Assets.Scripts.Domain_Services.Seal;
using Zenject;

namespace Assets.Scripts.Application.SealUseCase
{
    /// <summary>Сценарий «покормили тюленя»: сытость и очки уровня.</summary>
    public class SealFeedUseCase
    {
        private readonly SealSatietyService _satietyService;
        private readonly SealLevelService _levelService;

        [Inject]
        public SealFeedUseCase(SealSatietyService satietyService, SealLevelService levelService)
        {
            _satietyService = satietyService;
            _levelService = levelService;
        }

        public void Execute()
        {
            _satietyService.AddSatiety();
            _levelService.AddFeedValueToScore();
        }
    }
}

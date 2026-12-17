using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Services.Seal;
using Zenject;

namespace Assets.Scripts.Application.SealUseCase
{
    public class SealHappyApplyUseCase
    {
        private readonly SealStateData _sealStateData;
        private readonly SealLevelService _levelService;

        [Inject]
        public SealHappyApplyUseCase(
            SealStateData sealStateData,
            SealLevelService levelService)
        {
            _sealStateData = sealStateData;
            _levelService = levelService;
        }

        public void Execute(float value)
        {
            if (_sealStateData.HasLeft ||
                _sealStateData.IsReadyForRelease)
                return;

            _sealStateData.Happy += value;

            if (value > 0f)
                _levelService.AddPlayValueToScore();
        }
    }
}
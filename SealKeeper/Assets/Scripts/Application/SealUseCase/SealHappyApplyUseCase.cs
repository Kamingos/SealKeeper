using Assets.Scripts.Domain_Models.Seal;
using Zenject;

namespace Assets.Scripts.Application.SealUseCase
{
    public class SealHappyApplyUseCase
    {
        private SealStateData _sealStateData;

        [Inject]
        public SealHappyApplyUseCase(SealStateData sealStateData)
        {
            _sealStateData = sealStateData;
        }

        public void Execute(float value)
        {
            _sealStateData.Happy += value;
        }
    }
}

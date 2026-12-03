using Assets.Scripts.Domain_Models.Seal;
using System;

namespace Assets.Scripts.Domain_Services.Seal
{
    /// <summary>
    /// Смена стадии тюленя. Числовых значений по стадиям здесь нет, поэтому конфиги не нужны.
    /// </summary>
    public sealed class SealStageService
    {
        private readonly SealStateData _data;

        public SealStageService(SealStateData data)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
        }

        public bool IsFinalStage => _data.Stage == SealStage.Adult;

        /// <summary>
        /// Шкала уровня заполнена: переходим на следующую стадию,
        /// а у взрослого отмечаем, что его пора выпускать.
        /// </summary>
        public void CompleteStage()
        {
            if (IsFinalStage)
            {
                _data.IsReadyForRelease = true;
                return;
            }

            _data.Stage = _data.Stage + 1; // событие OnStageChanged
        }
    }
}

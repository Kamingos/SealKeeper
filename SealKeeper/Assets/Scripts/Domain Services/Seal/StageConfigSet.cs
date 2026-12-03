using Assets.Scripts.Domain_Models.Seal;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Domain_Configs.Seal
{
    /// <summary>
    /// Набор из четырёх конфигов (по одному на стадию) с выбором по текущей стадии.
    /// Нужен сервисам, чтобы не дублировать словарь и проверки.
    /// </summary>
    public sealed class StageConfigSet
    {
        private readonly Dictionary<SealStage, SealStageConfig> _configs;

        public StageConfigSet(
            SealStageConfig belek,
            SealStageConfig kumutkan,
            SealStageConfig serka,
            SealStageConfig adult)
        {
            _configs = new Dictionary<SealStage, SealStageConfig>
            {
                { SealStage.Belek, Validate(belek, SealStage.Belek) },
                { SealStage.Kumutkan, Validate(kumutkan, SealStage.Kumutkan) },
                { SealStage.Serka, Validate(serka, SealStage.Serka) },
                { SealStage.Adult, Validate(adult, SealStage.Adult) },
            };
        }

        public SealStageConfig Get(SealStage stage) => _configs[stage];

        private static SealStageConfig Validate(SealStageConfig config, SealStage expected)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config), $"Не передан конфиг для стадии {expected}.");

            if (config.Stage != expected)
                throw new ArgumentException(
                    $"Конфиг стадии {config.Stage} передан на место стадии {expected}.", nameof(config));

            return config;
        }
    }
}
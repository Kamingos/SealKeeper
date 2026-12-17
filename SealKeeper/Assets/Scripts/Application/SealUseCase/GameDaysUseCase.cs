using System;
using R3;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Models.Time;
using Assets.Scripts.Domain_Models.GameData;

namespace Assets.Scripts.Application.SealUseCase
{
    public sealed class GameDaysUseCase : IDisposable
    {
        private readonly IDisposable _hours;

        public GameDaysUseCase(GameTimeData time, GameData game)
        {
            // Новый сеанс начинается в первый день, обычно в 08:00.
            float startHour = time.Hours;
            _hours = time.OnHoursChanged.Subscribe(hour =>
            {
                float elapsed = (time.Day - 1) * 24f + hour - startHour;
                int days = Math.Max(0, (int)(elapsed / 24f));
                // В текущем GameData setter прибавляет переданное число.
                if (days > game.CurrentDaysCount)
                    game.CurrentDaysCount = days - game.CurrentDaysCount;
            });
        }

        public void Dispose() => _hours.Dispose();
    }
}

using System;
using R3;
using Assets.Scripts.Domain_Models.Seal;
using Assets.Scripts.Domain_Models.Time;
using Assets.Scripts.Domain_Models.GameData;

namespace Assets.Scripts.Application.SealUseCase
{
    public sealed class GameRatingUseCase : IDisposable
    {
        private readonly CompositeDisposable _subscriptions = new();

        public GameRatingUseCase(SealStateData seal, GameData game)
        {
            // В текущем GameData setter прибавляет переданное число.
            seal.OnHasLeftChanged.Subscribe(left =>
            {
                if (left) game.CurrentRating = -game.CurrentRating;
            }).AddTo(_subscriptions);

            seal.OnReadyForReleaseChanged.Subscribe(ready =>
            {
                if (ready && !seal.HasLeft)
                    game.CurrentRating = 150 - game.CurrentRating;
            }).AddTo(_subscriptions);
        }

        public void Dispose() => _subscriptions.Dispose();
    }
}

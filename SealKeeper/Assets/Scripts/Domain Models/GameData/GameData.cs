using R3;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Scripts.Domain_Models.GameData
{
    public class GameData : IDisposable
    {
        public Observable<int> OnCurrentRatingChanged => _CurrentRating;
        public Observable<int> OnCurrentDaysCountChanged => _currentDaysCount;

        private readonly ReactiveProperty<int> _CurrentRating = new(100);
        private readonly ReactiveProperty<int> _currentDaysCount = new(0);

        public int CurrentDaysCount
        {
            get => _currentDaysCount.Value;
            set => _currentDaysCount.Value += value;
        }

        public int CurrentRating
        {
            get => _CurrentRating.Value;
            set => _CurrentRating.Value += value;
        }

        public void Dispose()
        {
            _currentDaysCount.Dispose();
            _CurrentRating.Dispose();
        }
    }
}

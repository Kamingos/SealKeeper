using System;

public sealed class GameClock
{
    public event Action<int> HourChanged; // новый час
    public event Action<DayPhase> PhaseChanged; // день / ночь
    public event Action<int> DayChanged; // номер нового дня

    private float _sunrise; // час восхода - 5
    private float _sunset; // час заката - 22
    private float _dayHoursPerSec; // скорость игровых часов днём
    private float _nightHoursPerSec; // скорость игровых часов ночью
    private float _hours;

    public int Day { get; private set; }
    public float Hours => _hours;
    public int Hour => (int)_hours;
    public int Minute => (int)((_hours - Hour) * 60f);
    public string TimeString => $"{Hour:00}:{Minute:00}";

    public float Sunrise => _sunrise;
    public float Sunset => _sunset;

    public bool IsDay => _hours >= _sunrise && _hours < _sunset;
    public DayPhase Phase => IsDay ? DayPhase.Day : DayPhase.Night;

    public void Init(float dayRealSeconds, float nightRealSeconds,
                     float sunrise = 5f, float sunset = 22f, float startHour = 8f)
    {
        _sunrise = sunrise;
        _sunset = sunset;

        float dayHours = sunset - sunrise; // 17
        float nightHours = 24f - dayHours; // 7

        _dayHoursPerSec = dayHours / Math.Max(1f, dayRealSeconds);
        _nightHoursPerSec = nightHours / Math.Max(1f, nightRealSeconds);

        _hours = startHour % 24f;
        Day = 1;
    }

    public void Tick(float deltaTime)
    {
        float remaining = deltaTime;

        // Идём по отрезкам до ближайшей границы (восход / закат / полночь),
        // потому что на каждом отрезке скорость времени своя.
        while (remaining > 0f)
        {
            int prevHour = Hour;
            DayPhase prevPhase = Phase;

            float speed = IsDay ? _dayHoursPerSec : _nightHoursPerSec;
            float boundary = NextBoundary();
            float timeToBoundary = (boundary - _hours) / speed;

            if (remaining < timeToBoundary)
            {
                _hours += remaining * speed;
                remaining = 0f;
            }
            else
            {
                _hours = boundary;
                remaining -= timeToBoundary;

                if (_hours >= 24f)
                {
                    _hours = 0f;
                    Day++;
                    DayChanged?.Invoke(Day);
                }
            }

            if (Hour != prevHour) HourChanged?.Invoke(Hour);
            if (Phase != prevPhase) PhaseChanged?.Invoke(Phase);
        }
    }

    private float NextBoundary()
    {
        if (IsDay) return _sunset; // днём ждём закат
        return _hours >= _sunset ? 24f : _sunrise; // ночью: до полуночи или до восхода
    }
}

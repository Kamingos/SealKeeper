using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.Domain_Models.DayCycle
{
    public sealed class DayCycleSettings
    {
        public float Sunrise { get; }
        public float Sunset { get; }
        public float DayRealSeconds { get; }
        public float NightRealSeconds { get; }

        public DayCycleSettings(float dayMinutes = 21f, float nightMinutes = 9f,
                                float sunrise = 5f, float sunset = 22f)
        {
            DayRealSeconds = dayMinutes * 60f;
            NightRealSeconds = nightMinutes * 60f;
            Sunrise = sunrise; Sunset = sunset;
        }
    }
}
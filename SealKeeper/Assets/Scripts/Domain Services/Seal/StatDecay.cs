namespace Assets.Scripts.Domain_Services.Seal
{
    /// <summary>Общая арифметика спада показателя с нижней границей.</summary>
    internal static class StatDecay
    {
        /// <summary>
        /// Уменьшает значение на amount, но не ниже floor.
        /// Если значение уже не выше floor, оно не меняется (граница значение не поднимает).
        /// </summary>
        public static float Apply(float current, float amount, float floor)
        {
            if (amount <= 0f || current <= floor)
                return current;

            float next = current - amount;
            return next < floor ? floor : next;
        }
    }
}
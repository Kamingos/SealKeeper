namespace Assets.Scripts.Domain_Models.Seal
{
    /// <summary>
    /// Стадии роста байкальской нерпы (см. GDD, раздел 8).
    /// Порядок значений важен: переход на следующую стадию = значение + 1.
    /// </summary>
    public enum SealStage
    {
        Belek = 0,     // Белёк
        Kumutkan = 1,  // Кумуткан
        Serka = 2,     // Серка
        Adult = 3      // Взрослая особь (последняя стадия)
    }
}

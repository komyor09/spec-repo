namespace GreenhouseControl
{
    // Общий класс для режимов полива.
    public abstract class WateringMode
    {
        public abstract string Name { get; }

        // Отвечает на вопрос: должен ли полив сейчас работать?
        public abstract bool NeedWatering(bool isWatering, double moisture);
    }
}

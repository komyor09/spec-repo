namespace GreenhouseControl
{
    // Абстрактный (общий) класс для всех датчиков.
    // Создать просто "датчик" нельзя, можно только его наследников.
    public abstract class Sensor
    {
        private readonly double _minValue;
        private readonly double _maxValue;

        protected Sensor(double value, double minValue, double maxValue)
        {
            _minValue = minValue;
            _maxValue = maxValue;

            SetValue(value);
        }

        // Инкапсуляция: читать значение могут все,
        // а изменить можно только через SetValue.
        public double Value { get; private set; }

        public void SetValue(double value)
        {
            // Не даём значению выйти за допустимые пределы.
            Value = Math.Clamp(value, _minValue, _maxValue);
        }

        // Каждый датчик сам решает, как показать значение
        // и как его оценить (полиморфизм).
        public abstract string GetText();

        public abstract string GetStatus();
    }
}

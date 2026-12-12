namespace GreenhouseControl
{
    // Датчик температуры — наследник класса Sensor.
    public class TemperatureSensor : Sensor
    {
        public TemperatureSensor(double value)
            : base(value, -50, 100)
        {
        }

        public double MinTemperature { get; private set; } = 15;

        public double MaxTemperature { get; private set; } = 30;

        public bool IsNormal =>
            Value >= MinTemperature && Value <= MaxTemperature;

        public void SetLimits(double min, double max)
        {
            if (min >= max)
                throw new ArgumentException(
                    "Минимальная температура должна быть ниже максимальной.");

            MinTemperature = min;
            MaxTemperature = max;
        }

        public override string GetText()
        {
            return $"Температура: {Value:F1} °C";
        }

        public override string GetStatus()
        {
            if (Value < MinTemperature)
                return "Температура слишком низкая!";

            if (Value > MaxTemperature)
                return "Температура слишком высокая!";

            return "Температура в норме.";
        }
    }
}

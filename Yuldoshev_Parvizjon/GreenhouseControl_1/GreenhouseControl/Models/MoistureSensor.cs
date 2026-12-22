namespace GreenhouseControl
{
    // Датчик влажности почвы — наследник класса Sensor.
    public class MoistureSensor : Sensor
    {
        // Границы: 30% и ниже — сухо, выше 60% — влажно.
        public const double DryLevel = 30;
        public const double WetLevel = 60;

        public MoistureSensor(double value)
            : base(value, 0, 100)
        {
        }

        public override string GetText()
        {
            return $"Влажность почвы: {Value:F0}%";
        }

        public override string GetStatus()
        {
            if (Value <= DryLevel)
                return "Почва сухая!";

            if (Value <= WetLevel)
                return "Влажность средняя";

            return "Почва влажная";
        }
    }
}

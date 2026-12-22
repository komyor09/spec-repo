namespace GreenhouseControl
{
    // Теплица состоит из двух датчиков и режима полива.
    public class Greenhouse
    {
        public Greenhouse(string name, double temperature, double moisture)
        {
            Name = name;
            Temperature = new TemperatureSensor(temperature);
            Moisture = new MoistureSensor(moisture);
            Mode = new ManualMode();
        }

        public string Name { get; }

        public TemperatureSensor Temperature { get; }

        public MoistureSensor Moisture { get; }

        public WateringMode Mode { get; set; }

        public bool IsWatering { get; private set; }

        public void StartWatering()
        {
            IsWatering = true;
        }

        public void StopWatering()
        {
            IsWatering = false;
        }

        // Спрашиваем у режима, нужен ли полив.
        // Теплица не знает, какой именно это режим (полиморфизм).
        public void UpdateWatering()
        {
            IsWatering = Mode.NeedWatering(IsWatering, Moisture.Value);
        }

        // При поливе почва намокает, без полива — высыхает.
        public void UpdateMoisture()
        {
            if (IsWatering)
                Moisture.SetValue(Moisture.Value + 3);
            else
                Moisture.SetValue(Moisture.Value - 0.5);
        }
    }
}

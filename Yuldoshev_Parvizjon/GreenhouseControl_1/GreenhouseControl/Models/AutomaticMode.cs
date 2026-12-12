namespace GreenhouseControl
{
    // Автоматический режим: сам включает и выключает полив.
    public class AutomaticMode : WateringMode
    {
        public override string Name => "Автоматический";

        public override bool NeedWatering(bool isWatering, double moisture)
        {
            if (moisture <= MoistureSensor.DryLevel)
                return true;

            if (moisture >= MoistureSensor.WetLevel)
                return false;

            // Между 30% и 60% продолжаем делать то, что делали.
            return isWatering;
        }
    }
}

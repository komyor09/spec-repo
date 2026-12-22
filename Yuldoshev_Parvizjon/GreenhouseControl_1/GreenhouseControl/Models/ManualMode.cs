namespace GreenhouseControl
{
    // Ручной режим: полив меняет только пользователь кнопками.
    public class ManualMode : WateringMode
    {
        public override string Name => "Ручной";

        public override bool NeedWatering(bool isWatering, double moisture)
        {
            // Ничего не решаем сами, оставляем как есть.
            return isWatering;
        }
    }
}

using System.Data;

namespace GreenhouseControl
{
    // Интерфейс: говорит, ЧТО умеет хранилище,
    // но не говорит, КАК оно это делает.
    public interface IStorage
    {
        void SaveTemperature(double temperature);

        void SaveWatering(bool isEnabled, string mode, double soilMoisture);

        void SaveSettings(double minTemperature, double maxTemperature);

        (double MinTemperature, double MaxTemperature) GetSettings();

        DataTable GetTemperatureHistory();

        DataTable GetWateringHistory();
    }
}

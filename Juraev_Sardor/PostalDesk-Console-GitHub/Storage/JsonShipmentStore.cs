using System.Text.Json;
using PostalDesk.Domain;

namespace PostalDesk.Storage;

public interface IShipmentStore
{
    TResult Read<TResult>(Func<IReadOnlyList<Shipment>, TResult> operation);
    TResult Write<TResult>(Func<List<Shipment>, TResult> operation);
}

public sealed class JsonShipmentStore(string path, bool demoData) : IShipmentStore
{
    private readonly object gate = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public TResult Read<TResult>(Func<IReadOnlyList<Shipment>, TResult> operation)
    {
        lock (gate)
            return operation(Load());
    }

    public TResult Write<TResult>(Func<List<Shipment>, TResult> operation)
    {
        lock (gate)
        {
            var shipments = Load();
            var result = operation(shipments);
            Save(shipments);
            return result;
        }
    }

    private List<Shipment> Load()
    {
        if (!File.Exists(path))
        {
            var shipments = demoData ? DemoShipments() : new List<Shipment>();
            Save(shipments);
            return shipments;
        }

        using var file = File.OpenRead(path);
        var rows = JsonSerializer.Deserialize<List<StoredShipment>>(file, JsonOptions)
            ?? throw new InvalidDataException("Файл журнала не содержит списка отправлений.");
        return rows.Select(row => row.ToShipment()).ToList();
    }

    private void Save(List<Shipment> shipments)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + ".tmp";
        try
        {
            using (var file = File.Create(temporary))
                JsonSerializer.Serialize(file, shipments.Select(StoredShipment.From), JsonOptions);
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private static List<Shipment> DemoShipments()
    {
        var start = DateTimeOffset.UtcNow.AddDays(-3);
        var sender = new Contact("Учебный отправитель", "Худжанд", "Учебное отделение");
        var sample = new List<Shipment>();
        var cities = new[] { "Душанбе", "Истаравшан", "Исфара", "Пенджикент", "Бохтар" };
        var notes = new[] { "Зарегистрировано в отделении", "Отправлено из отделения",
            "Поступило в отделение назначения", "Выдано получателю" };
        int[] stages = [1, 2, 3, 2, 4];

        for (var i = 0; i < cities.Length; i++)
        {
            var contact = new Contact("Учебный получатель", cities[i], "Учебное отделение");
            var events = Enumerable.Range(1, stages[i]).Select(stage =>
                new TrackingEvent((ShipmentStatus)stage, start.AddHours(i * -2 + stage * 4), notes[stage - 1]));
            var kind = i % 2 == 0 ? ShipmentKind.Parcel : ShipmentKind.Letter;
            var weight = i % 2 == 0 ? 1.4m + i * .2m : .15m + i * .05m;
            sample.Add(new StoredShipment($"TJ-DEMO-00{i + 1}", kind, sender, contact, weight, events.ToArray())
                .ToShipment());
        }

        return sample;
    }

    private sealed record StoredShipment(string Number, ShipmentKind Kind, Contact Sender,
        Contact Recipient, decimal Weight, TrackingEvent[] Events)
    {
        public Shipment ToShipment() => Kind switch
        {
            ShipmentKind.Letter => new Letter(Number, Sender, Recipient, Weight, Events),
            ShipmentKind.Parcel => new Parcel(Number, Sender, Recipient, Weight, Events),
            _ => throw new InvalidDataException("Неизвестный вид отправления в журнале.")
        };

        public static StoredShipment From(Shipment shipment) =>
            new(shipment.Number, shipment.Kind, shipment.Sender, shipment.Recipient,
                shipment.Weight, shipment.History.ToArray());
    }
}

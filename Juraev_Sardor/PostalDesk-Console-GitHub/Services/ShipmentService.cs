using PostalDesk.Domain;
using PostalDesk.Storage;

namespace PostalDesk.Services;

public sealed class ShipmentService(IShipmentStore store, TimeProvider clock)
{
    public IReadOnlyList<Shipment> List() =>
        store.Read(all => all.OrderByDescending(shipment => shipment.AcceptedAt).ToArray());

    public Shipment? Find(string? number)
    {
        var normalized = number?.Trim();
        return store.Read(all => all.FirstOrDefault(shipment =>
            shipment.Number.Equals(normalized, StringComparison.OrdinalIgnoreCase)));
    }

    public string Accept(ShipmentKind kind, Contact sender, Contact recipient, decimal weight) =>
        store.Write(all =>
        {
            string number;
            do
            {
                number = $"TJ-{Guid.NewGuid():N}"[..15].ToUpperInvariant();
            }
            while (all.Any(shipment => shipment.Number == number));

            TrackingEvent[] events = [new(ShipmentStatus.Accepted, clock.GetUtcNow(),
                "Зарегистрировано в отделении")];
            var from = Clean(sender);
            var to = Clean(recipient);
            Shipment shipment = kind switch
            {
                ShipmentKind.Letter => new Letter(number, from, to, weight, events),
                ShipmentKind.Parcel => new Parcel(number, from, to, weight, events),
                _ => throw new ArgumentException("Выберите вид отправления.")
            };
            all.Add(shipment);
            return shipment.Number;
        });

    public void Advance(string number, ShipmentStatus expected, string? note) =>
        store.Write(all =>
        {
            var shipment = all.FirstOrDefault(item =>
                item.Number.Equals(number.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw new KeyNotFoundException("Отправление не найдено.");
            shipment.Advance(expected, clock.GetUtcNow(), note);
            return shipment;
        });

    private static Contact Clean(Contact contact) =>
        new(Required(contact.Name, 80), Required(contact.City, 60), Required(contact.Address, 140));

    private static string Required(string value, int max)
    {
        var text = value.Trim();
        if (text.Length == 0 || text.Length > max)
            throw new ArgumentException($"Укажите данные отправителя и получателя (до {max} символов для этого поля).");
        return text;
    }
}

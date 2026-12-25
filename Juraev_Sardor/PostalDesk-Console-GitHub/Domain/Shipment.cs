namespace PostalDesk.Domain;

public enum ShipmentKind { Letter = 1, Parcel = 2 }
public enum ShipmentStatus { Accepted = 1, InTransit, Arrived, Delivered }

public static class ShipmentLabels
{
    public static string Label(this ShipmentKind kind) => kind switch
    {
        ShipmentKind.Letter => "Письмо",
        ShipmentKind.Parcel => "Посылка",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public static string Label(this ShipmentStatus status) => status switch
    {
        ShipmentStatus.Accepted => "Принято",
        ShipmentStatus.InTransit => "В пути",
        ShipmentStatus.Arrived => "В отделении",
        ShipmentStatus.Delivered => "Выдано",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };
}

public sealed record Contact(string Name, string City, string Address);
public sealed record TrackingEvent(ShipmentStatus Status, DateTimeOffset At, string Note);

public abstract class Shipment
{
    private readonly List<TrackingEvent> history;

    protected Shipment(string number, Contact sender, Contact recipient, decimal weight,
        IEnumerable<TrackingEvent> events)
    {
        if (weight <= 0 || weight > MaxWeight)
            throw new ArgumentException($"Допустимая масса для этого вида — больше 0 и до {MaxWeight:0.###} кг.");
        Number = number;
        Sender = sender;
        Recipient = recipient;
        Weight = weight;
        history = events.ToList();
        History = history.AsReadOnly();
    }

    public string Number { get; }
    public Contact Sender { get; }
    public Contact Recipient { get; }
    public decimal Weight { get; }
    public IReadOnlyList<TrackingEvent> History { get; }
    public ShipmentStatus Status => history[^1].Status;
    public DateTimeOffset AcceptedAt => history[0].At;
    public abstract ShipmentKind Kind { get; }
    protected abstract decimal MaxWeight { get; }
    public abstract decimal Price { get; }
    public ShipmentStatus? NextStatus => Status switch
    {
        ShipmentStatus.Accepted => ShipmentStatus.InTransit,
        ShipmentStatus.InTransit => ShipmentStatus.Arrived,
        ShipmentStatus.Arrived => ShipmentStatus.Delivered,
        _ => null
    };

    public void Advance(ShipmentStatus expected, DateTimeOffset at, string? note)
    {
        if (Status != expected)
            throw new InvalidOperationException("Статус уже изменился. Откройте актуальную карточку.");
        var next = NextStatus ?? throw new InvalidOperationException("Отправление уже выдано.");
        var text = note?.Trim() ?? "";
        if (text.Length > 160)
            throw new ArgumentException("Комментарий должен содержать до 160 символов.");
        history.Add(new TrackingEvent(next, at < history[^1].At ? history[^1].At : at, text));
    }
}

public sealed class Letter(string number, Contact sender, Contact recipient, decimal weight,
    IEnumerable<TrackingEvent> events) : Shipment(number, sender, recipient, weight, events)
{
    public override ShipmentKind Kind => ShipmentKind.Letter;
    protected override decimal MaxWeight => 2m;
    public override decimal Price => Math.Round(5m + Weight * 10m, 2, MidpointRounding.AwayFromZero);
}

public sealed class Parcel(string number, Contact sender, Contact recipient, decimal weight,
    IEnumerable<TrackingEvent> events) : Shipment(number, sender, recipient, weight, events)
{
    public override ShipmentKind Kind => ShipmentKind.Parcel;
    protected override decimal MaxWeight => 20m;
    public override decimal Price => Math.Round(12m + Weight * 6m, 2, MidpointRounding.AwayFromZero);
}

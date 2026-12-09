namespace Poliklinika.Core.Models;

/// <summary>Кардиолог — приём средней цены.</summary>
public sealed class Cardiologist : Doctor
{
    public override string Specialty => "Кардиолог";

    public override DoctorKind Kind => DoctorKind.Cardiologist;

    public override decimal CalculateVisitPrice() => 2000m;

    public override int VisitDurationMinutes => 40;
}

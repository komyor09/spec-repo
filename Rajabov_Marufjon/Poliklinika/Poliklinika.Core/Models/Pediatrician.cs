namespace Poliklinika.Core.Models;

/// <summary>Педиатр — самый дешёвый приём.</summary>
public sealed class Pediatrician : Doctor
{
    public override string Specialty => "Педиатр";

    public override DoctorKind Kind => DoctorKind.Pediatrician;

    public override decimal CalculateVisitPrice() => 1200m;
}

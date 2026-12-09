namespace Poliklinika.Core.Models;

/// <summary>Хирург — приём дороже и длиннее.</summary>
public sealed class Surgeon : Doctor
{
    public override string Specialty => "Хирург";

    public override DoctorKind Kind => DoctorKind.Surgeon;

    public override decimal CalculateVisitPrice() => 2500m;

    public override int VisitDurationMinutes => 45;
}

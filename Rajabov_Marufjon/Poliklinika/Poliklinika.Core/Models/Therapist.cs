namespace Poliklinika.Core.Models;

/// <summary>Терапевт — обычный приём.</summary>
public sealed class Therapist : Doctor
{
    public override string Specialty => "Терапевт";

    public override DoctorKind Kind => DoctorKind.Therapist;
}

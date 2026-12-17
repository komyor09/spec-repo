using TravelAgency.Domain.Enums;

namespace TravelAgency.Application.Common;

/// <summary>Аутентифицированный пользователь, от имени которого выполняется операция.</summary>
public sealed record RequestingUser(Guid Id, string Email, string FullName, UserRole Role)
{
    public bool IsStaff => Role is UserRole.Agent or UserRole.Admin;
}

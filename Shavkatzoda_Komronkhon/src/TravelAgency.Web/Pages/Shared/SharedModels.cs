namespace TravelAgency.Web.Pages.Shared;

public sealed record PagerModel(int Page, int TotalPages, string PageName, IDictionary<string, string?> RouteValues);

public sealed record EmptyStateModel(string Icon, string Title, string Text, string? ActionText = null, string? ActionUrl = null);

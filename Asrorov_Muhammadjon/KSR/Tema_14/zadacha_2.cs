var free = false;
try
{
    Issue("Идиот", free);
}
catch (NotAvailableException ex)
{
    Console.WriteLine(ex.Message);
}

static void Issue(string title, bool free)
{
    if (!free) throw new NotAvailableException(title);
}

class NotAvailableException(string title)
    : Exception($"Книга «{title}» уже выдана");

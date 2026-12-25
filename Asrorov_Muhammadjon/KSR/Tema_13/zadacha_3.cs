var desk = new Desk();
desk.Issued += t => Console.WriteLine($"Экран: выдана «{t}»");
desk.Issued += t => Console.WriteLine($"Журнал: запись о «{t}»");
desk.Issue("Идиот");

class Desk
{
    public event Action<string>? Issued;
    public void Issue(string title) => Issued?.Invoke(title);
}

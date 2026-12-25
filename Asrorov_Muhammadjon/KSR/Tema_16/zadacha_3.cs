new Desk(new ConsoleNotifier()).Issue("Алхимик");

interface INotifier { void Send(string text); }
class ConsoleNotifier : INotifier
{ public void Send(string text) => Console.WriteLine($"Сообщение: {text}"); }
class Desk(INotifier notifier)
{
    public void Issue(string title) => notifier.Send($"выдана «{title}»");
}

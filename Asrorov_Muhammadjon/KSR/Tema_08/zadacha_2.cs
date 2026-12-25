new AudioBook().Print();

class Book
{
    public virtual void Print() => Console.WriteLine("Шахнаме, Фирдоуси");
}
class AudioBook : Book
{
    public override void Print()
    {
        base.Print();
        Console.WriteLine("Длительность: 12 ч 34 мин");
    }
}

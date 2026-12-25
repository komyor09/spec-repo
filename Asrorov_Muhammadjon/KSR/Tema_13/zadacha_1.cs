Func<int, decimal> student = d => d * 1m;
Func<int, decimal> other = d => d * 1.5m;
Print("Студент", student);
Print("Гость", other);

static void Print(string who, Func<int, decimal> rule) =>
    Console.WriteLine($"{who}: за 4 дня {rule(4)} сомони");

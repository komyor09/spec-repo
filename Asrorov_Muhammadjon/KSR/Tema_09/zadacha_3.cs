object[] readers = { new Student("Алишер"), new Teacher("Мадина") };
foreach (var r in readers)
{
    var text = r switch
    {
        Student s => $"{s.Name}: не более 3 книг",
        Teacher t => $"{t.Name}: не более 10 книг",
        _ => "Неизвестный читатель"
    };
    Console.WriteLine(text);
}

record Student(string Name);
record Teacher(string Name);

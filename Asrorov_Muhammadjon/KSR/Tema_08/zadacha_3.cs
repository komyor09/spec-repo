Reader[] readers = { new Student(), new Teacher(), new Student() };
int teachers = 0;
foreach (var r in readers)
    if (r is Teacher) teachers++;
Console.WriteLine($"Читателей: {readers.Length}, преподавателей: {teachers}");

class Reader { }
class Student : Reader { }
sealed class Teacher : Reader { }

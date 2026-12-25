string[] shelves = { "А", "Б" };
try
{
    Console.WriteLine(shelves[5]);
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("Такой полки нет");
}
finally
{
    Console.WriteLine("Поиск завершён");
}

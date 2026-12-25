var years = new List<int> { 1998, 2015, 2021, 2024 };
Predicate<int> isNew = y => y >= 2020;
Console.WriteLine("Новые: " + string.Join(", ", years.FindAll(isNew)));
Console.WriteLine("Старые: " + string.Join(", ", years.FindAll(y => y < 2020)));

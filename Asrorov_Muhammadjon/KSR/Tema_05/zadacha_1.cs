string input = "  Асроров Мухаммаджон  ";
string name = input.Trim();
string[] parts = name.Split(' ');
Console.WriteLine($"[{name}]");
Console.WriteLine($"{parts[0]} {parts[1][0]}.");

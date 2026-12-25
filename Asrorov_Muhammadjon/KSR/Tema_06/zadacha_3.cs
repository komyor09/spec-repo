var stock = new Stock { Total = 5, Issued = 2 };
Console.WriteLine($"Свободно: {stock.Free}");
stock.Issued = 5;
Console.WriteLine($"Свободно: {stock.Free}");

class Stock
{
    public int Total { get; init; }
    public int Issued { get; set; }
    public int Free => Total - Issued;
}

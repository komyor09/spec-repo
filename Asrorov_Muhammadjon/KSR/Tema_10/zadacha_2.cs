IFine[] rules = { new Daily(), new Free() };
foreach (var rule in rules)
    Console.WriteLine($"{rule.Name}: {rule.Calculate(10)}");

interface IFine
{
    string Name { get; }
    decimal Calculate(int days);
}
class Daily : IFine
{
    public string Name => "Посуточно";
    public decimal Calculate(int days) => days * 1.5m;
}
class Free : IFine
{
    public string Name => "Без штрафа";
    public decimal Calculate(int days) => 0;
}

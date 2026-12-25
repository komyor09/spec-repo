Item[] items = { new Book(), new Magazine(), new Item() };
foreach (var item in items)
    Console.WriteLine($"{item.GetType().Name}: {item.LoanDays} дн.");

class Item { public virtual int LoanDays => 3; }
class Book : Item { public override int LoanDays => 14; }
class Magazine : Item { public override int LoanDays => 7; }

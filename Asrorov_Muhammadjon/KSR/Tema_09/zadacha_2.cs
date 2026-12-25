Report a = new FullReport();
Report b = new ShortReport();
a.Print();
b.Print();

class Report { public virtual void Print() => Console.WriteLine("Обычный отчёт"); }
class FullReport : Report
{ public override void Print() => Console.WriteLine("Полный отчёт"); }
class ShortReport : Report
{ public new void Print() => Console.WriteLine("Краткий отчёт"); }

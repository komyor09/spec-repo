using AutoService.Domain.Discounts;
using AutoService.Domain.Entities;
using AutoService.Domain.Enums;
using AutoService.Domain.Exceptions;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Исходные данные: клиент с автомобилем, механик, услуга, запчасть
var client = new Client("Рахимов Далер", "+992 92 700 11 22");
var car = client.AddCar("Opel", "Astra", 2008, "1234 ab 02", null, 187_500);
var mechanic = new Mechanic("Каримов Фируз", "+992 92 700 33 44",
    new DateTime(2021, 3, 1), Specialization.Locksmith, 5);
var pads = new Service("Замена колодок", 1.5m, 120m, Specialization.Locksmith);
var wiring = new Service("Ремонт проводки", 2m, 150m, Specialization.Electrician);
var part = new SparePart("BRK-204", "Колодки передние", 145.50m, 3);

// Полный цикл заявки
var request = new RepairRequest("261225-001",
    client, car, "Скрип при торможении");
Console.WriteLine($"Заявка {request.Number}: {request.Car}");
Show();
request.StartDiagnostics();
Show();
request.AddWork(pads, mechanic);
request.AddPart(part, 2);
Console.WriteLine($"  работы {request.WorksSum:N2}, " +
    $"запчасти {request.PartsSum:N2}");
Console.WriteLine($"  остаток на складе: {part.Stock}");

// Нарушения правил: каждое должно закончиться понятным отказом
Try("Работа электрика слесарю", () => request.AddWork(wiring, mechanic));
Try("Списание 5 комплектов", () => request.AddPart(part, 5));
Try("Готова без согласования", () => request.Complete());

request.ApplyDiscount(new LoyalClientDiscount(completedVisits: 6));
Console.WriteLine($"  скидка {request.DiscountPercent} %, итого {request.Total:N2}");
request.SendForApproval();
Show();
request.Approve();
Show();
Try("Правка согласованной сметы", () => request.AddPart(part, 1));
request.StartWork();
Show();
request.Complete();
Show();

Try("Оплата с недостачей", () =>
    request.Pay(new CashPayment(request.Total, received: 400m)));
var payment = new CashPayment(request.Total, received: 450m);
request.Pay(payment);
Show();
Console.WriteLine($"  сдача {payment.Change:N2}");
Try("Отмена выданной заявки", request.Cancel);

void Show() => Console.WriteLine($"  статус: {request.Status.ToRussian()}");

void Try(string title, Action action)
{
    try
    {
        action();
        Console.WriteLine($"  ! {title}: правило не сработало");
    }
    catch (DomainException ex)
    {
        Console.WriteLine($"  [{ex.GetType().Name}] {title}:");
        Console.WriteLine($"      {ex.Message}");
    }
}

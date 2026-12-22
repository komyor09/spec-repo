using PrintShop.Models;

namespace PrintShop.Tests;

/// <summary>ТЕСТЫ ЗАКАЗА: цена, оплата, статусы, событие и отчёт.</summary>
public class OrderTests
{
    /// <summary>Вспомогательный метод: заказ на 1900 сом (листовки 1000 + баннер 900).</summary>
    private Order CreateOrder()
    {
        Order order = new Order(new PersonCustomer { Name = "Иванов", Phone = "+992 92 111 22 33" });
        order.AddItem(new Flyer { Format = "A5", Quantity = 500 });
        order.AddItem(new Banner { Width = 3, Height = 1, Quantity = 1 });
        return order;
    }

    [Fact]
    public void Order_Price_Is_Sum_Of_Items()
    {
        Order order = CreateOrder();

        Assert.Equal(1900m, order.GetPrice());
    }

    [Fact]
    public void Payment_Reduces_Debt()
    {
        Order order = CreateOrder();

        order.AddPayment(new Payment { Amount = 1000 });

        Assert.Equal(900m, order.Debt);
    }

    [Fact]
    public void Payment_More_Than_Debt_Throws_Exception()
    {
        Order order = CreateOrder();

        Assert.Throws<OrderValidationException>(() => order.AddPayment(new Payment { Amount = 5000 }));
    }

    [Fact]
    public void Empty_Order_Cannot_Be_Saved()
    {
        Order order = new Order(new CompanyCustomer { Name = "Кафе", Phone = "+992 90 700 80 90" });

        Assert.Throws<OrderValidationException>(() => order.Validate());
    }

    [Fact]
    public void Unpaid_Order_Cannot_Be_Issued()
    {
        Order order = CreateOrder();
        order.NextStatus();   // Новый → В печати
        order.NextStatus();   // В печати → Готов

        // Выдать нельзя: заказ не оплачен.
        Assert.Throws<OrderValidationException>(() => order.NextStatus());
        Assert.Equal(OrderStatus.Ready, order.Status);
    }

    [Fact]
    public void Paid_Order_Can_Be_Issued()
    {
        Order order = CreateOrder();
        order.AddPayment(new Payment { Amount = 1900 });

        order.NextStatus();
        order.NextStatus();
        order.NextStatus();

        Assert.Equal(OrderStatus.Issued, order.Status);
    }

    [Fact]
    public void StatusChanged_Event_Is_Raised()
    {
        Order order = CreateOrder();
        int count = 0;
        order.StatusChanged += o => count++;   // подписываемся на событие

        order.NextStatus();

        Assert.Equal(1, count);
    }

    [Fact]
    public void Only_New_Order_Can_Be_Cancelled()
    {
        Order order = CreateOrder();
        order.NextStatus();   // заказ уже в печати

        Assert.Throws<OrderValidationException>(() => order.Cancel());
    }

    [Fact]
    public void Report_Does_Not_Count_Cancelled_Orders()
    {
        Order active = CreateOrder();
        Order cancelled = CreateOrder();
        cancelled.Cancel();
        List<Order> orders = new List<Order> { active, cancelled };

        Assert.Equal(1900m, Report.TotalRevenue(orders));
        Assert.Equal(2, Report.RevenueByKind(orders).Count);   // листовки и баннер
    }
}

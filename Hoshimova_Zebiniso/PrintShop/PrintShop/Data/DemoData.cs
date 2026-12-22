using PrintShop.Models;

namespace PrintShop.Data;

/// <summary>
/// ДЕМО-ДАННЫЕ: при первом запуске добавляем пользователей, клиентов и заказы,
/// чтобы было что показать. static class — объект создавать не нужно.
/// </summary>
public static class DemoData
{
    public static void AddIfEmpty(Database db)
    {
        UserRepository users = new UserRepository(db);
        if (users.FindByLogin("admin") == null)
        {
            users.Add("admin", "admin123", UserRole.Admin);
            users.Add("manager", "manager123", UserRole.Manager);
        }

        CustomerRepository customerRepo = new CustomerRepository(db);
        if (customerRepo.GetAll().Count > 0)
            return;

        customerRepo.Add(new PersonCustomer { Name = "Иванов Алишер", Phone = "+992 92 111 22 33" });
        customerRepo.Add(new CompanyCustomer { Name = "Кафе «Шарк»", Phone = "+992 90 700 80 90" });
        List<Customer> customers = customerRepo.GetAll();

        OrderRepository orderRepo = new OrderRepository(db, customerRepo);

        Order first = new Order(customers[0]);
        first.AddItem(new BusinessCard { Quantity = 200 });
        orderRepo.Add(first);

        Order second = new Order(customers[1]);
        second.AddItem(new Flyer { Format = "A5", Quantity = 500 });
        second.AddItem(new Banner { Width = 3, Height = 1, Quantity = 1 });
        orderRepo.Add(second);
        orderRepo.AddPayment(second, new Payment { Amount = 1000 });
    }
}

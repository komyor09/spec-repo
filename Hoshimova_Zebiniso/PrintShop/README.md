# Типография: учёт заказов на печать

Курсовой проект по ООП. C# / Windows Forms / SQLite.

Запуск: открыть `PrintShop.slnx` в Visual Studio и нажать F5.
База `typography.db` создаётся сама при первом запуске (с демо-данными).

Вход (демо-пользователи):

| Логин | Пароль | Роль |
|---|---|---|
| admin | admin123 | Администратор — всё, включая удаление и отчёт |
| manager | manager123 | Менеджер — заказы, оплаты, клиенты |

```
PrintShop/
  Models/
    PrintProduct       абстрактное изделие (+ BusinessCard, Flyer, Banner)
    Customer           абстрактный клиент (+ PersonCustomer, CompanyCustomer)
    Order              заказ: позиции, оплаты, статусы, событие StatusChanged
    Payment, User      оплата; пользователь и роль (пароль хранится как хэш SHA-256)
    IPriced            интерфейс "у объекта есть цена"
    OrderValidationException  собственное исключение
    Report             отчёты и поиск на LINQ
  Data/
    IRepository<T>     обобщённый интерфейс репозитория
    Database           подключение и создание таблиц
    CustomerRepository, OrderRepository, UserRepository   SQL-запросы
    DemoData           демо-данные при первом запуске
  Program.cs           точка входа: база → окно входа → главное окно
  LoginForm            окно входа
  MainForm             главное окно (вкладки «Заказы», «Клиенты», «Отчёт»)
  OrderForm            окно нового заказа (несколько позиций)
  CustomerForm         окно нового клиента
  (*.Designer.cs — код окон, созданный дизайнером Visual Studio)
tests/PrintShop.Tests/ тесты xUnit: ProductTests (изделия, пароль), OrderTests (заказ, оплата, статусы, отчёт)
```

Тесты: в Visual Studio — меню «Тест» → «Запустить все тесты», или команда `dotnet test`.

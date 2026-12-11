using System;
namespace Museum
{
    // Интерфейс: любой билет должен уметь рассчитывать стоимость.
    public interface IPrice
    {
        decimal CalculatePrice();
    }

    // Абстракция: общие характеристики всех билетов.
    public abstract class Ticket : IPrice
    {
        // Инкапсуляция: поля скрыты, изменить их извне нельзя.
        private string excursion;
        private decimal price;
        private int quantity;
        public string Excursion { get { return excursion; } }
        public decimal Price { get { return price; } }
        public int Quantity { get { return quantity; } }
        public abstract string Type { get; }

        protected Ticket(string excursion, decimal price, int quantity)
        {
            if (quantity < 1 || price < 0)
                throw new ArgumentException("Неверные данные билета");
            this.excursion = excursion;
            this.price = price;
            this.quantity = quantity;
        }
        public abstract decimal CalculatePrice();
    }

    // Наследование: взрослый билет наследует класс Ticket.
    public class AdultTicket : Ticket
    {
        public AdultTicket(string excursion, decimal price, int quantity)
            : base(excursion, price, quantity) { }
        public override string Type { get { return "Взрослый"; } }
        public override decimal CalculatePrice()
        {
            return Price * Quantity;
        }
    }

    // Наследование: детский билет имеет скидку 50%.
    public class ChildTicket : Ticket
    {
        public ChildTicket(string excursion, decimal price, int quantity)
            : base(excursion, price, quantity) { }
        public override string Type { get { return "Детский"; } }
        public override decimal CalculatePrice()
        {
            return Price * Quantity / 2;
        }
    }
}

namespace Museum
{
    // Класс экскурсии: название и цена одного взрослого билета.
    public class Excursion
    {
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public Excursion(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
        public override string ToString()
        {
            return Name + " — " + Price + " с.";
        }
    }
}

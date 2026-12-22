namespace PrintShop.Models;

/// <summary>
/// ПЕЧАТНОЕ ИЗДЕЛИЕ — главный абстрактный класс программы.
///
///  • АБСТРАКЦИЯ   — класс abstract: нельзя создать "просто изделие", только визитки, листовки или баннер.
///  • ИНКАПСУЛЯЦИЯ — тираж хранится в закрытом поле, а свойство Quantity проверяет значение.
///  • НАСЛЕДОВАНИЕ — BusinessCard, Flyer и Banner наследуют этот класс.
///  • ПОЛИМОРФИЗМ  — метод GetPrice() у каждого наследника считает цену по-своему.
/// </summary>
public abstract class PrintProduct : IPriced
{
    private int _quantity = 1;

    /// <summary>Тираж (сколько штук напечатать). Меньше 1 — ошибка.</summary>
    public int Quantity
    {
        get { return _quantity; }
        set
        {
            if (value < 1)
                throw new OrderValidationException("Тираж должен быть не меньше 1.");
            _quantity = value;
        }
    }

    /// <summary>Название вида изделия ("Визитки", "Листовки", "Баннер").</summary>
    public abstract string KindName { get; }

    /// <summary>Цена изделия. abstract — формулу пишет каждый наследник.</summary>
    public abstract decimal GetPrice();

    /// <summary>
    /// Описание для таблицы. virtual — наследник МОЖЕТ заменить его своим (так делают Flyer и Banner).
    /// </summary>
    public virtual string Description => KindName + ", " + Quantity + " шт.";
}

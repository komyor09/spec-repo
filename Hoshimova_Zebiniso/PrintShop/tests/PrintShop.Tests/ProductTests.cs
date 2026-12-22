using PrintShop.Models;

namespace PrintShop.Tests;

/// <summary>
/// ТЕСТЫ ИЗДЕЛИЙ. Каждый метод с атрибутом [Fact] — отдельный тест:
/// создаём объект, вызываем метод и проверяем результат через Assert.
/// </summary>
public class ProductTests
{
    [Fact]
    public void BusinessCard_Price_Is_050_Per_Card()
    {
        BusinessCard cards = new BusinessCard { Quantity = 200 };

        Assert.Equal(100m, cards.GetPrice());   // 200 × 0,50 = 100
    }

    [Fact]
    public void Flyer_Price_Depends_On_Format()
    {
        Flyer flyer = new Flyer { Format = "A5", Quantity = 500 };

        Assert.Equal(1000m, flyer.GetPrice());  // 500 × 2 = 1000
    }

    [Fact]
    public void Banner_Price_Depends_On_Area()
    {
        Banner banner = new Banner { Width = 3, Height = 1, Quantity = 1 };

        Assert.Equal(900m, banner.GetPrice());  // 300 × 3 м² × 1 = 900
    }

    [Fact]
    public void Flyer_Wrong_Format_Throws_Exception()
    {
        Flyer flyer = new Flyer();

        // Assert.Throws проверяет, что код внутри бросает нужное исключение.
        Assert.Throws<OrderValidationException>(() => flyer.Format = "A3");
    }

    [Fact]
    public void Quantity_Zero_Throws_Exception()
    {
        BusinessCard cards = new BusinessCard();

        Assert.Throws<OrderValidationException>(() => cards.Quantity = 0);
    }

    [Fact]
    public void Password_Is_Checked_By_Hash()
    {
        User user = new User { Login = "admin", PasswordHash = User.HashPassword("admin123") };

        Assert.True(user.CheckPassword("admin123"));
        Assert.False(user.CheckPassword("12345"));
    }
}

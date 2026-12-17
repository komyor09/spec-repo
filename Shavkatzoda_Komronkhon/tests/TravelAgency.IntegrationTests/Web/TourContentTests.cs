extern alias web;

using TourContent = web::TravelAgency.Web.Infrastructure.TourContent;

namespace TravelAgency.IntegrationTests.Web;

public class TourContentTests
{
    [Fact]
    public void Parse_PlainText_IsTreatedAsIntro()
    {
        var content = TourContent.Parse("Первый абзац\nпродолжение.\n\nВторой абзац.");

        content.Intro.Should().Equal("Первый абзац продолжение.", "Второй абзац.");
        content.Summary.Should().Be("Первый абзац продолжение.");
        content.Program.Should().BeEmpty();
        content.Gallery.Should().BeEmpty();
    }

    [Fact]
    public void Parse_MarkedUpDescription_SplitsIntoSections()
    {
        const string description = """
            Вступление.

            ## Главное
            - Закат над кальдерой
            ## Программа
            - День 1 | Прилёт | Трансфер в отель.
            - Свободный день | Пляж
            ## Включено
            - Завтраки
            ## Не включено
            - Виза
            ## Галерея
            - https://example.com/a.jpg | Ия | Автор, CC BY 4.0
            - не ссылка | пропускается
            ## Полезно знать
            - Розетки типа F.
            """;

        var content = TourContent.Parse(description);

        content.Intro.Should().Equal("Вступление.");
        content.Highlights.Should().Equal("Закат над кальдерой");
        content.Program.Should().HaveCount(2);
        content.Program[0].Label.Should().Be("День 1");
        content.Program[0].Title.Should().Be("Прилёт");
        content.Program[0].Text.Should().Be("Трансфер в отель.");
        content.Program[1].Label.Should().Be("День 2");
        content.Program[1].Title.Should().Be("Свободный день");
        content.Included.Should().Equal("Завтраки");
        content.Excluded.Should().Equal("Виза");
        content.Gallery.Should().ContainSingle().Which.Credit.Should().Be("Автор, CC BY 4.0");
        content.Other.Should().ContainSingle().Which.Lines.Should().Equal("Розетки типа F.");
    }
}

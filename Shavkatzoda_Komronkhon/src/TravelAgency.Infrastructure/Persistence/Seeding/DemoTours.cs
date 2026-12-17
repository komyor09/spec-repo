using System.Text;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Infrastructure.Persistence.Seeding;

/// <summary>
/// Демонстрационный каталог туров для локального запуска.
/// Описание собирается в простую разметку, которую веб-интерфейс показывает разделами
/// (см. TourContent в TravelAgency.Web): вводный текст, «## Главное», «## Программа»,
/// «## Включено», «## Не включено», «## Галерея».
/// Фото: обложки — Unsplash (Unsplash License), галереи — Wikimedia Commons (CC0 / CC BY / CC BY-SA, автор указан в подписи).
/// </summary>
internal static class DemoTours
{
    private static string Unsplash(string id) => $"https://images.unsplash.com/photo-{id}?auto=format&fit=crop&w=1600&q=80";

    private sealed record Demo(
        string Title,
        string Destination,
        decimal Price,
        int Seats,
        int StartsInDays,
        int Days,
        string? Cover,
        string[] Intro,
        string[] Highlights,
        string[] Program,
        string[] Included,
        string[] Excluded,
        string[] Gallery);

    public static IEnumerable<Tour> Create(DateTime today)
    {
        foreach (var t in Catalog)
        {
            var start = today.AddDays(t.StartsInDays);
            yield return Tour.Create(
                t.Title,
                t.Destination,
                t.Price,
                t.Seats,
                start,
                start.AddDays(t.Days),
                BuildDescription(t),
                CoverOf(t)).Value;
        }
    }

    /// <summary>Обложка — фото с Unsplash, а если его нет — первое фото галереи.</summary>
    private static string? CoverOf(Demo t) =>
        t.Cover ?? t.Gallery.Select(line => line.Split('|')[0].Trim()).FirstOrDefault();

    private static string BuildDescription(Demo t)
    {
        var sb = new StringBuilder();
        sb.AppendJoin("\n\n", t.Intro).Append("\n\n");
        Section(sb, "Главное", t.Highlights);
        Section(sb, "Программа", t.Program);
        Section(sb, "Включено", t.Included);
        Section(sb, "Не включено", t.Excluded);
        Section(sb, "Галерея", t.Cover is null ? t.Gallery : [$"{t.Cover} | {t.Title} | Unsplash", .. t.Gallery]);
        return sb.ToString().TrimEnd();
    }

    private static void Section(StringBuilder sb, string title, IEnumerable<string> items)
    {
        sb.Append("## ").Append(title).Append('\n');
        foreach (var item in items)
            sb.Append("- ").Append(item).Append('\n');
    }

    private static readonly Demo[] Catalog =
    [
        new("Огни Дубая", "ОАЭ", 1290m, 24, 21, 7, Unsplash("1512453979798-5ea266f8880c"),
            ["Неделя в самом футуристичном городе Ближнего Востока: небоскрёбы и пустыня, старые рынки и пляжи Персидского залива в одной поездке.",
             "Живём в отеле 5* на Джумейре с завтраками; программа построена так, чтобы экскурсии чередовались со свободными днями у моря."],
            ["Смотровая площадка Бурдж-Халифы на 124-м этаже на закате",
             "Сафари на джипах по красным дюнам и ужин в бедуинском лагере",
             "Старый Дубай: абра через залив, рынки специй и золота",
             "Свободные дни на пляже Джумейра с видом на Бурдж-эль-Араб"],
            ["День 1 | Прилёт | Встреча в аэропорту, трансфер в отель, вечерняя прогулка по набережной Дубай-Марины.",
             "День 2 | Современный Дубай | Бурдж-Халифа, Dubai Mall и шоу поющих фонтанов.",
             "День 3 | Старый город | Район Аль-Фахиди, переправа на абре, рынки специй и золота, музей Дубая.",
             "День 4 | Пустыня | Сафари на джипах по дюнам, катание на верблюдах, ужин и шоу в лагере.",
             "Дни 5–6 | Море и свободное время | Пляж Джумейра, по желанию — аквапарк или Абу-Даби с мечетью шейха Зайда.",
             "День 7 | Вылет | Завтрак, трансфер в аэропорт."],
            ["Проживание в отеле 5* с завтраками", "Трансферы аэропорт — отель — аэропорт", "Экскурсии по программе с русскоговорящим гидом",
             "Билет на 124-й этаж Бурдж-Халифы", "Джип-сафари с ужином", "Медицинская страховка"],
            ["Авиаперелёт", "Туристический сбор отеля (около 5 $ за ночь)", "Обеды и ужины, кроме ужина в пустыне"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d0/Madinat_Jumeirah-Dubai3303.JPG/1280px-Madinat_Jumeirah-Dubai3303.JPG | Мадинат Джумейра и Бурдж-эль-Араб | Diego Delso, CC BY-SA 3.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/eb/Burj_Al-Arab_%2813996844503%29.jpg/1280px-Burj_Al-Arab_%2813996844503%29.jpg | Бурдж-эль-Араб вечером | Marco Becerra, CC BY 2.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d2/A_car_on_Dubai_Dune_bashing.jpg/1280px-A_car_on_Dubai_Dune_bashing.jpg | Джип-сафари по дюнам | iMahesh, CC BY-SA 4.0"
            ]),

        new("Романтический Париж", "Франция", 1650m, 16, 35, 6, Unsplash("1502602898657-3e91760cbb34"),
            ["Классический Париж без спешки: главные музеи с гидом, вечерняя Сена, кварталы художников и Версаль.",
             "Живём в бутик-отеле в квартале Марэ — в пешей доступности от Лувра, Нотр-Дама и острова Сите."],
            ["Лувр и музей Орсе с искусствоведом — без очередей",
             "Вечерний круиз по Сене и огни Эйфелевой башни",
             "Монмартр, базилика Сакре-Кёр и кафе художников",
             "Целый день в Версале: дворец и сады"],
            ["День 1 | Прилёт | Трансфер в отель, прогулка по Марэ и площади Вогезов.",
             "День 2 | Лувр и сады | Лувр с гидом, сад Тюильри, Пале-Рояль; вечером — круиз по Сене.",
             "День 3 | Остров Сите | Нотр-Дам, Сент-Шапель, Латинский квартал и Люксембургский сад.",
             "День 4 | Версаль | Дворец, Зеркальная галерея, сады и Трианоны.",
             "День 5 | Монмартр и Орсе | Утром Монмартр и Сакре-Кёр, днём — импрессионисты в Орсе.",
             "День 6 | Вылет | Свободное утро для покупок, трансфер в аэропорт."],
            ["Бутик-отель 4* в Марэ с завтраками", "Трансферы из аэропорта и обратно", "Музейный пропуск Paris Museum Pass на 4 дня",
             "Экскурсии с русскоговорящим гидом", "Круиз по Сене", "Медицинская страховка"],
            ["Авиаперелёт", "Шенгенская виза", "Городской туристический налог"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/60/Seine_Pont_Royal_Louvre_Paris.jpg/1280px-Seine_Pont_Royal_Louvre_Paris.jpg | Сена, Королевский мост и Лувр | Wolfgang Moroder, CC BY-SA 3.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/92/Paris%2C_Sacr%C3%A9-C%C5%93ur_de_Montmartre_--_2014_--_1193.jpg/1280px-Paris%2C_Sacr%C3%A9-C%C5%93ur_de_Montmartre_--_2014_--_1193.jpg | Базилика Сакре-Кёр на Монмартре | Dietmar Rabich, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/b7/Paris_-_The_Eiffel_Tower_in_spring_-_2307.jpg/1280px-Paris_-_The_Eiffel_Tower_in_spring_-_2307.jpg | Эйфелева башня весной | Jorge Royan, CC BY-SA 3.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e5/Seine_wide.jpg/1280px-Seine_wide.jpg | Ночная Сена | Jean-Pierre Lavoie, CC BY-SA 3.0"
            ]),

        new("Бали: храмы и рисовые террасы", "Индонезия", 1480m, 20, 28, 10, Unsplash("1537996194471-e657df975ab4"),
            ["Две стороны Бали за одну поездку: зелёный Убуд с храмами, террасами и йогой, а затем — океан, серфинг и закаты Семиньяка.",
             "Первая половина тура — в бутик-отеле в джунглях Убуда, вторая — на вилле с собственным бассейном у пляжа."],
            ["Рисовые террасы Тегаллаланг и Джатилувих",
             "Храмы Танах Лот, Улувату и Улун Дану Братан",
             "Рассвет на вулкане Батур",
             "Вилла с бассейном в Семиньяке"],
            ["День 1 | Прилёт | Трансфер в Убуд, приветственный ужин.",
             "День 2 | Убуд | Лес обезьян, дворец Убуда, рынок ремёсел, вечером — танец кечак.",
             "День 3 | Рисовые террасы | Тегаллаланг, кофейная плантация, водопад Тегенунган.",
             "День 4 | Вулкан Батур | Подъём к рассвету, завтрак на вершине, горячие источники.",
             "День 5 | Горы и озёра | Храм Улун Дану Братан, Джатилувих, водопад Гитгит.",
             "Дни 6–9 | Океан | Переезд в Семиньяк, храм Танах Лот на закате, Улувату, урок сёрфинга, свободные дни.",
             "День 10 | Вылет | Трансфер в аэропорт."],
            ["Проживание: 5 ночей в Убуде, 4 ночи на вилле в Семиньяке", "Завтраки ежедневно", "Экскурсии с гидом и трансферы",
             "Урок сёрфинга", "Медицинская страховка"],
            ["Авиаперелёт", "Туристический сбор Бали (около 10 $)", "Спа-процедуры и обеды"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/8a/Rice_terraces%2C_Bali.jpg/1280px-Rice_terraces%2C_Bali.jpg | Рисовые террасы Бали | Vyacheslav Argenberg, CC BY 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/88/Jatiluwih_rice_terraces.jpg/1280px-Jatiluwih_rice_terraces.jpg | Рисовые террасы Джатилувих | Imacim, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f5/Tanah_Lot%2C_Bali%2C_Indonesia%2C_20220827_1008_1159.jpg/1280px-Tanah_Lot%2C_Bali%2C_Indonesia%2C_20220827_1008_1159.jpg | Храм Танах Лот | Jakub Hałun, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e0/Sunset%2C_Kuta%2C_Bali%2C_Indonesia%2C_20220825_1755_0879.jpg/1280px-Sunset%2C_Kuta%2C_Bali%2C_Indonesia%2C_20220825_1755_0879.jpg | Закат на пляже Кута | Jakub Hałun, CC BY-SA 4.0"
            ]),

        new("Мальдивы: вилла над водой", "Мальдивы", 3290m, 10, 45, 7, Unsplash("1514282401047-d79a71a590e8"),
            ["Неделя на частном острове-резорте, где из виллы можно спуститься прямо в лагуну. Идеально для медового месяца и тех, кто хочет полностью отключиться.",
             "Полный пансион, перелёт на гидросамолёте и программа на воде уже включены — на месте остаётся только выбрать, чем заняться."],
            ["Вилла над водой со стеклянным полом и террасой",
             "Снорклинг с мантами и черепахами на домашнем рифе",
             "Ужин на песчаной косе под звёздами",
             "Перелёт на гидросамолёте над атоллами"],
            ["День 1 | Прилёт | Гидросамолёт из Мале на остров, заселение, закат на террасе.",
             "День 2 | Риф | Снорклинг на домашнем рифе с инструктором.",
             "День 3 | Манты | Морская прогулка к станции очистки скатов-мант.",
             "День 4 | Спа | Спа-программа для двоих, вечером — кино под открытым небом.",
             "День 5 | Песчаная коса | Пикник и ужин на необитаемой косе.",
             "День 6 | Свободный день | Каякинг, сапборд или дайвинг по желанию.",
             "День 7 | Вылет | Гидросамолёт в Мале."],
            ["Вилла над водой, полный пансион", "Перелёт на гидросамолёте туда и обратно", "Снорклинг-снаряжение и две морские прогулки",
             "Спа-программа 60 минут", "Медицинская страховка"],
            ["Авиаперелёт до Мале", "Дайвинг с аквалангом", "Алкогольные напитки"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/22/Diamonds_Thudufushi_Beach_and_Water_Villas%2C_May_2017_-09.jpg/1280px-Diamonds_Thudufushi_Beach_and_Water_Villas%2C_May_2017_-09.jpg | Виллы над водой | Martin Falbisoner, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/32/Diamonds_Thudufushi_Beach_and_Water_Villas%2C_May_2017_-08.jpg/1280px-Diamonds_Thudufushi_Beach_and_Water_Villas%2C_May_2017_-08.jpg | Лагуна и пляж острова | Martin Falbisoner, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/3b/Diamonds_Thudufushi_Beach_and_Water_Villas%2C_May_2017_-04.jpg/1280px-Diamonds_Thudufushi_Beach_and_Water_Villas%2C_May_2017_-04.jpg | Причал к водным виллам | Martin Falbisoner, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/c/c7/Diamonds_Thudufushi_Beach_and_Water_Villas%2C_May_2017_-03.jpg/1280px-Diamonds_Thudufushi_Beach_and_Water_Villas%2C_May_2017_-03.jpg | Водные виллы на рассвете | Martin Falbisoner, CC BY-SA 4.0"
            ]),

        new("Санторини и Кикладские острова", "Греция", 1390m, 18, 40, 8, Unsplash("1570077188670-e3a8d69ac5ff"),
            ["Белые домики над кальдерой, вулканические пляжи и неспешная жизнь Киклад: Санторини, Наксос и Парос за одну поездку.",
             "Перемещаемся между островами на скоростных паромах, живём в отелях с видом на Эгейское море."],
            ["Закат в Ие — одно из самых красивых зрелищ Средиземноморья",
             "Катамаран к вулкану и горячим источникам",
             "Дегустация вин ассиртико на винодельне",
             "Портара на Наксосе и рыбацкие деревни Пароса"],
            ["День 1 | Прилёт | Трансфер в отель на Фире, ужин с видом на кальдеру.",
             "День 2 | Санторини | Фира, Имеровигли и пеший маршрут до Ии к закату.",
             "День 3 | Вулкан | Катамаран к вулкану Неа-Камени и горячим источникам, обед на борту.",
             "День 4 | Вино и пляжи | Винодельня, Красный и Чёрный пляжи, древняя Акротири.",
             "Дни 5–6 | Наксос | Паром на Наксос, Портара, старый город, горные деревни.",
             "День 7 | Парос | Наусса и Паракия, свободное время на пляже.",
             "День 8 | Вылет | Паром на Санторини, трансфер в аэропорт."],
            ["Отели 4* с завтраками", "Паромы между островами", "Катамаран к вулкану с обедом", "Винная дегустация",
             "Трансферы и медицинская страховка"],
            ["Авиаперелёт", "Шенгенская виза", "Туристический налог отелей"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/27/1000_Three_domes_of_Oia_in_Santorini_Photo_by_Giles_Laurent.jpg/1280px-1000_Three_domes_of_Oia_in_Santorini_Photo_by_Giles_Laurent.jpg | Три синих купола Ии | Giles Laurent, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/af/07-17-2012_-_Oia_-_Santorini_-_Greece_-_15.jpg/1280px-07-17-2012_-_Oia_-_Santorini_-_Greece_-_15.jpg | Ия над кальдерой | Norbert Nagel, CC BY-SA 3.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d7/Crater_rim_-_Fira_-_Santorini_-_Greece_-_10.jpg/1280px-Crater_rim_-_Fira_-_Santorini_-_Greece_-_10.jpg | Фира на краю кратера | Norbert Nagel, CC BY-SA 3.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1e/Naxos_%CE%9D%CE%AC%CE%BE%CE%BF%CF%82_Chora_2020-08-20_34_Portara_%CE%A0%CE%BF%CF%81%CF%84%CE%AC%CF%81%CE%B1_Blues_Star_Ferry_Delos.jpg/1280px-Naxos_%CE%9D%CE%AC%CE%BE%CE%BF%CF%82_Chora_2020-08-20_34_Portara_%CE%A0%CE%BF%CF%81%CF%84%CE%AC%CF%81%CE%B1_Blues_Star_Ferry_Delos.jpg | Портара на Наксосе | Manfred Werner (Tsui), CC BY-SA 4.0"
            ]),

        new("Стамбул: два континента", "Турция", 690m, 30, 14, 5, Unsplash("1524231757912-21f4fe3a7200"),
            ["Город на двух континентах: византийские соборы и османские мечети, базары, Босфор и уличная еда, которую хочется пробовать бесконечно.",
             "Отель в историческом центре Султанахмет — главные достопримечательности в десяти минутах пешком."],
            ["Айя-София, Голубая мечеть и дворец Топкапы",
             "Гранд-базар и Египетский рынок специй",
             "Круиз по Босфору на закате",
             "Гастрономическая прогулка по азиатскому Кадыкёю"],
            ["День 1 | Прилёт | Трансфер, вечерняя прогулка по Султанахмету.",
             "День 2 | Византия и Османы | Айя-София, Голубая мечеть, Цистерна Базилика, Топкапы.",
             "День 3 | Базары и Босфор | Гранд-базар, рынок специй, круиз по Босфору на закате.",
             "День 4 | Азиатская сторона | Паром в Кадыкёй, гастротур, вечер в Галате.",
             "День 5 | Вылет | Свободное утро, трансфер в аэропорт."],
            ["Отель 4* в Султанахмете с завтраками", "Трансферы", "Экскурсии с гидом и входные билеты", "Круиз по Босфору",
             "Гастрономическая прогулка", "Медицинская страховка"],
            ["Авиаперелёт", "Обеды и ужины, кроме гастротура"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/77/Blue_Mosque_Courtyard_Dusk_Wikimedia_Commons.jpg/1280px-Blue_Mosque_Courtyard_Dusk_Wikimedia_Commons.jpg | Двор Голубой мечети в сумерках | Benh LIEU SONG, CC BY-SA 3.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/c/c2/Sultan_Ahmed_Mosque_2022_5.jpg/1280px-Sultan_Ahmed_Mosque_2022_5.jpg | Голубая мечеть | kallerna, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/6e/Sultanahmet%2C_Istanbul_%28P1100255%29.jpg/1280px-Sultanahmet%2C_Istanbul_%28P1100255%29.jpg | Паромы на Босфоре | Matti Blume, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1f/Sample_of_Tee_-_Grand_Bazaar.JPG/1280px-Sample_of_Tee_-_Grand_Bazaar.JPG | Чай и специи на Гранд-базаре | Martin Falbisoner, CC BY-SA 4.0"
            ]),

        new("Токио и Киото", "Япония", 2890m, 14, 60, 9, Unsplash("1540959733332-eab4deabeeaf"),
            ["Две Японии за одну поездку: неоновый Токио будущего и Киото с тысячей храмов, садами и чайными домиками.",
             "Между городами — синкансэн, в Киото — ночь в традиционном рёкане с онсэном и ужином кайсэки."],
            ["Перекрёсток Сибуя и ночной Синдзюку",
             "Тысячи красных ворот-тории в храме Фусими Инари",
             "Бамбуковая роща Арасияма и храм Кинкаку-дзи",
             "Ночь в рёкане и чайная церемония"],
            ["День 1 | Прилёт в Токио | Трансфер, вечерняя прогулка по Синдзюку.",
             "День 2 | Классический Токио | Асакуса, храм Сэнсо-дзи, сад императорского дворца, Гиндза.",
             "День 3 | Современный Токио | Сибуя, Харадзюку, цифровой музей teamLab.",
             "День 4 | Фудзи | Поездка к озеру Кавагутико и виды на гору Фудзи.",
             "День 5 | Синкансэн в Киото | Переезд, храм Киёмидзу-дэра и квартал Гион.",
             "День 6 | Киото | Фусими Инари, Кинкаку-дзи, сад камней Рёан-дзи.",
             "День 7 | Арасияма | Бамбуковая роща, храм Тэнрю-дзи, ночь в рёкане.",
             "Дни 8–9 | Нара и вылет | Олени и Великий Будда в Наре, возвращение и вылет."],
            ["Отели 4* и ночь в рёкане", "Завтраки, ужин кайсэки в рёкане", "JR Pass на 7 дней", "Экскурсии с гидом",
             "Чайная церемония", "Медицинская страховка"],
            ["Авиаперелёт", "Обеды и ужины", "Карманные расходы на метро в Токио"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/83/Kiyomizu-dera%2C_Kyoto%2C_November_2016_-01.jpg/1280px-Kiyomizu-dera%2C_Kyoto%2C_November_2016_-01.jpg | Храм Киёмидзу-дэра осенью, Киото | Martin Falbisoner, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/de/Water_reflection_of_Kinkaku-ji_Temple_a_sunny_day%2C_Kyoto%2C_Japan.jpg/1280px-Water_reflection_of_Kinkaku-ji_Temple_a_sunny_day%2C_Kyoto%2C_Japan.jpg | Золотой павильон Кинкаку-дзи | Basile Morin, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/4c/Series-N700a-Mt.Fuji.jpg/1280px-Series-N700a-Mt.Fuji.jpg | Синкансэн на фоне Фудзи | MaedaAkihiko, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d6/Shibuya_crossing_at_night%2C_Tokyo%2C_Japan.jpg/1280px-Shibuya_crossing_at_night%2C_Tokyo%2C_Japan.jpg | Перекрёсток Сибуя ночью | Joli Rumi, CC BY-SA 4.0"
            ]),

        new("Швейцарские Альпы", "Швейцария", 2350m, 12, 50, 7, Unsplash("1530122037265-a5f1f91d3b99"),
            ["Самые красивые горные железные дороги мира, ледники, Маттерхорн и деревни, будто сошедшие с открытки.",
             "Передвигаемся только на поездах с панорамными окнами, живём в уютных шале с видом на горы."],
            ["Панорамный поезд Glacier Express",
             "Церматт и вид на Маттерхорн",
             "Юнгфрауйох — «вершина Европы» на высоте 3454 м",
             "Долина 72 водопадов Лаутербруннен"],
            ["День 1 | Цюрих | Прилёт, прогулка по старому городу и набережной.",
             "День 2 | Люцерн | Капельбрюкке, озеро и подъём на гору Пилатус.",
             "День 3 | Интерлакен | Переезд, вечер между двумя озёрами.",
             "День 4 | Юнгфрауйох | Поезд к «вершине Европы», ледяной дворец и ледник Алеч.",
             "День 5 | Лаутербруннен | Водопады Штауббах и Трюммельбах, деревня Мюррен.",
             "День 6 | Glacier Express | Панорамный поезд в Церматт.",
             "День 7 | Маттерхорн | Подъём на Горнерграт, возвращение в Цюрих и вылет."],
            ["Отели и шале 3–4* с завтраками", "Swiss Travel Pass на 8 дней", "Билеты на Glacier Express, Юнгфрауйох и Горнерграт",
             "Ужин с фондю", "Медицинская страховка"],
            ["Авиаперелёт", "Шенгенская виза", "Обеды и ужины, кроме фондю"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/c/c9/CH.VS.Zermatt_2021-10-17_Matterhorn_8726.jpg/1280px-CH.VS.Zermatt_2021-10-17_Matterhorn_8726.jpg | Маттерхорн над Церматтом | Roy Egloff, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/5/5c/CH.VS.Zermatt_Sunnegga_Grindjisee_Matterhorn_9034_16x9-R_16K.jpg/1280px-CH.VS.Zermatt_Sunnegga_Grindjisee_Matterhorn_9034_16x9-R_16K.jpg | Маттерхорн и озеро Гриндьизее | Roy Egloff, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/21/Matterhorn%2C_March_2019_%2801%29.jpg/1280px-Matterhorn%2C_March_2019_%2801%29.jpg | Маттерхорн зимой | Liridon, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/5/55/Stop%21_Train%21.jpg/1280px-Stop%21_Train%21.jpg | Горная железная дорога зимой | JoachimKohler-HB, CC BY-SA 4.0"
            ]),

        new("Вечный Рим", "Италия", 1190m, 22, 30, 5, Unsplash("1552832230-c0197dd311b5"),
            ["Две тысячи лет истории на каждом шагу: Колизей и форумы, Ватикан, барочные площади и лучшая паста в тратториях Трастевере.",
             "Отель рядом с площадью Навона — по вечерам Рим лучше всего изучать пешком."],
            ["Колизей и Римский форум с гидом-историком",
             "Ватиканские музеи и Сикстинская капелла",
             "Фонтан Треви, Пантеон и площадь Навона",
             "Мастер-класс по пасте в Трастевере"],
            ["День 1 | Прилёт | Трансфер, вечерняя прогулка: Пантеон, Навона, Треви.",
             "День 2 | Античный Рим | Колизей, Римский форум и Палатин.",
             "День 3 | Ватикан | Музеи, Сикстинская капелла, собор Святого Петра и купол.",
             "День 4 | Вкус Рима | Рынок Кампо-деи-Фиори, мастер-класс по пасте, вилла Боргезе.",
             "День 5 | Вылет | Свободное утро, трансфер в аэропорт."],
            ["Отель 4* у площади Навона с завтраками", "Трансферы", "Билеты без очереди в Колизей и Ватикан",
             "Экскурсии с гидом", "Кулинарный мастер-класс", "Медицинская страховка"],
            ["Авиаперелёт", "Шенгенская виза", "Городской налог (около 6 € за ночь)"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bb/Exterior_of_the_Colosseum_20150813.jpg/1280px-Exterior_of_the_Colosseum_20150813.jpg | Колизей вечером | Suicasmo, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/33/Pantheon_in_Rome_%281%29.jpg/1280px-Pantheon_in_Rome_%281%29.jpg | Пантеон | Krzysztof Golik, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d7/Forum_romanum_6k_%285760x2097%29.jpg/1280px-Forum_romanum_6k_%285760x2097%29.jpg | Римский форум | BeBo86, CC BY-SA 3.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/fe/Foro_Romano_visto_dal_Vittoriano_Roma.jpg/1280px-Foro_Romano_visto_dal_Vittoriano_Roma.jpg | Форум с холма Витториано | Wolfgang Moroder, CC BY-SA 3.0"
            ]),

        new("Памир: по Крыше мира", "Таджикистан", 980m, 12, 25, 10, null,
            ["Одна из самых красивых горных дорог планеты: Памирский тракт ведёт через перевалы выше 4000 метров, Ваханский коридор вдоль Афганистана и бирюзовые высокогорные озёра.",
             "Путешествуем на внедорожниках с опытными водителями, ночуем в гостевых домах памирских семей — это лучший способ узнать культуру Бадахшана."],
            ["Ваханский коридор и вид на Гиндукуш",
             "Древние крепости Ямчун и Каахка",
             "Озеро Каракуль на высоте 3900 м",
             "Горячие источники Бибифатима"],
            ["День 1 | Душанбе | Встреча, обзорная экскурсия, ужин с таджикским пловом.",
             "День 2 | В Калаи-Хумб | Перевал Хабуработ, дорога вдоль реки Пяндж.",
             "День 3 | Хорог | Ботанический сад — один из самых высокогорных в мире.",
             "Дни 4–5 | Ваханский коридор | Крепости Каахка и Ямчун, источники Бибифатима, петроглифы.",
             "День 6 | Перевал Харгуш | Выход на Памирское плато, озёра Булункуль и Яшилкуль.",
             "День 7 | Мургаб | Самый высокогорный город Таджикистана, юрты киргизских кочевников.",
             "День 8 | Каракуль | Перевал Акбайтал (4655 м) и озеро Каракуль.",
             "Дни 9–10 | Возвращение | Переезд в Душанбе, прощальный ужин, вылет."],
            ["Внедорожник с водителем на весь маршрут", "Гостевые дома и отель в Душанбе", "Полный пансион в горах",
             "Пропуск в ГБАО", "Гид-проводник", "Медицинская страховка"],
            ["Авиаперелёт до Душанбе", "Вход в Ботанический сад и музеи", "Личные расходы"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a7/Yamchun_fortress_frontal.jpg/1280px-Yamchun_fortress_frontal.jpg | Крепость Ямчун | Papouten, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/db/Yamchun_fortress_and_Wakhan_valley_%2831701709151%29.jpg/1280px-Yamchun_fortress_and_Wakhan_valley_%2831701709151%29.jpg | Ямчун и Ваханская долина | Hans Birger Nilsen, CC BY-SA 2.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/30/Yamchun_fortress_%2830977261794%29.jpg/1280px-Yamchun_fortress_%2830977261794%29.jpg | Руины крепости Ямчун | Hans Birger Nilsen, CC BY-SA 2.0"
            ]),

        new("Нью-Йорк без пересадок", "США", 2190m, 16, 55, 6, Unsplash("1496442226666-8d4d0e62e6e9"),
            ["Город, который никогда не спит: небоскрёбы Манхэттена, Бродвей, Центральный парк и десятки районов со своим характером.",
             "Отель в Мидтауне — Таймс-сквер, Рокфеллер-центр и Пятая авеню рядом."],
            ["Вид с Empire State Building и Top of the Rock",
             "Мюзикл на Бродвее",
             "Пешком по Бруклинскому мосту",
             "Статуя Свободы и остров Эллис"],
            ["День 1 | Прилёт | Трансфер, вечерняя Таймс-сквер.",
             "День 2 | Мидтаун | Рокфеллер-центр, Пятая авеню, Центральный парк, Метрополитен-музей.",
             "День 3 | Даунтаун | Статуя Свободы, Уолл-стрит, мемориал 9/11, Бруклинский мост.",
             "День 4 | Районы | Хай-Лайн, Челси-маркет, Гринвич-Виллидж; вечером — мюзикл.",
             "День 5 | Бруклин | Дамбо, Уильямсбург, ужин с видом на Манхэттен.",
             "День 6 | Вылет | Свободное утро, трансфер в аэропорт."],
            ["Отель 4* в Мидтауне", "Трансферы", "New York CityPASS", "Билет на мюзикл", "Экскурсии с гидом", "Медицинская страховка"],
            ["Авиаперелёт", "Виза США", "Питание", "Налог отеля"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f0/Brooklyn_Bridge_and_the_Lower_Manhattan_skyline_from_Pebble_Beach%2C_New_York.jpg/1280px-Brooklyn_Bridge_and_the_Lower_Manhattan_skyline_from_Pebble_Beach%2C_New_York.jpg | Бруклинский мост и Нижний Манхэттен | Christian David, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/41/Lower_Manhattan_from_Jersey_City_November_2014_panorama_2.jpg/1280px-Lower_Manhattan_from_Jersey_City_November_2014_panorama_2.jpg | Панорама Нижнего Манхэттена | King of Hearts, CC BY-SA 3.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/ba/Lower_Manhattan_from_Jersey_City_September_2020_panorama.jpg/1280px-Lower_Manhattan_from_Jersey_City_September_2020_panorama.jpg | Манхэттен с берега Джерси-Сити | King of Hearts, CC BY-SA 4.0"
            ]),

        new("Северное сияние Исландии", "Исландия", 1990m, 12, 70, 6, Unsplash("1504893524553-b855bce32c67"),
            ["Страна льда и огня зимой: охота за северным сиянием, водопады в ледяных оковах, чёрные пляжи и айсберги в лагуне.",
             "Путешествуем небольшой группой на джипе с гидом, который следит за прогнозом сияния и выбирает лучшие точки."],
            ["Две ночные охоты за северным сиянием",
             "Золотое кольцо: Тингвеллир, Гейсир и Гюдльфосс",
             "Ледниковая лагуна Йокульсаурлоун и Бриллиантовый пляж",
             "Купание в Голубой лагуне"],
            ["День 1 | Рейкьявик | Прилёт, прогулка к церкви Хадльгримскиркья и концертному залу Харпа.",
             "День 2 | Золотое кольцо | Тингвеллир, гейзер Строккур, водопад Гюдльфосс; ночью — охота за сиянием.",
             "День 3 | Южный берег | Водопады Сельяландсфосс и Скоугафосс, чёрный пляж Рейнисфьяра.",
             "День 4 | Лагуна айсбергов | Йокульсаурлоун и Бриллиантовый пляж, вторая охота за сиянием.",
             "День 5 | Голубая лагуна | Возвращение в Рейкьявик через геотермальные поля, купание.",
             "День 6 | Вылет | Трансфер в аэропорт."],
            ["Отели 3–4* с завтраками", "Джип-тур с гидом по программе", "Две ночные охоты за сиянием", "Билет в Голубую лагуну",
             "Трансферы и медицинская страховка"],
            ["Авиаперелёт", "Шенгенская виза", "Обеды и ужины"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/fa/Church_of_light.jpg/1280px-Church_of_light.jpg | Северное сияние над церковью | AstroAnthony, CC BY 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/25/J%C3%B6kuls%C3%A1rl%C3%B3n%2C_Iceland%2C_20240719_1143_2545.jpg/1280px-J%C3%B6kuls%C3%A1rl%C3%B3n%2C_Iceland%2C_20240719_1143_2545.jpg | Ледниковая лагуна Йокульсаурлоун | Jakub Hałun, CC BY 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/70/Sk%C3%B3gafoss_Waterfall%2C_Iceland%2C_20240720_1318_2975.jpg/1280px-Sk%C3%B3gafoss_Waterfall%2C_Iceland%2C_20240720_1318_2975.jpg | Водопад Скоугафосс | Jakub Hałun, CC BY 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/6e/Iceland_-_2017-02-22_-_Gullfoss_-_3684.jpg/1280px-Iceland_-_2017-02-22_-_Gullfoss_-_3684.jpg | Водопад Гюдльфосс зимой | Pierre-Selim Huard, CC BY 4.0"
            ]),

        new("Самарканд и Бухара", "Узбекистан", 890m, 25, 32, 5, null,
            ["Две жемчужины Великого шёлкового пути: лазурные купола Самарканда и глиняный лабиринт старой Бухары, где время будто остановилось.",
             "Между городами едем на скоростном поезде «Афросиаб», живём в отелях в исторических центрах."],
            ["Площадь Регистан — три медресе с мозаиками XV–XVII веков",
             "Некрополь Шахи-Зинда — улица голубых мавзолеев",
             "Минарет Калян и ансамбль Пои-Калян в Бухаре",
             "Вечер у пруда Ляби-Хауз и плов в чайхане"],
            ["День 1 | Самарканд | Встреча, Регистан днём и в вечерней подсветке.",
             "День 2 | Наследие Тимура | Гур-Эмир, мечеть Биби-Ханым, Сиабский базар, Шахи-Зинда.",
             "День 3 | Поезд в Бухару | «Афросиаб», вечер у Ляби-Хауз.",
             "День 4 | Старая Бухара | Арк, Пои-Калян, торговые купола, медресе Мир-Араб.",
             "День 5 | Вылет | Свободное утро, трансфер в аэропорт."],
            ["Отели в исторических центрах с завтраками", "Билеты на скоростной поезд", "Экскурсии с гидом и входные билеты",
             "Ужин с пловом в чайхане", "Трансферы и медицинская страховка"],
            ["Авиаперелёт", "Обеды и ужины, кроме плова", "Плата за фотосъёмку в музеях"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/fe/%D0%A1%D0%B0%D0%BC%D0%B0%D1%80%D0%BA%D0%B0%D0%BD%D0%B4._%D0%9F%D0%BB%D0%BE%D1%89%D0%B0%D0%B4%D1%8C-%D0%A0%D0%B5%D0%B3%D0%B8%D1%81%D1%82%D0%B0%D0%BD.jpg/1280px-%D0%A1%D0%B0%D0%BC%D0%B0%D1%80%D0%BA%D0%B0%D0%BD%D0%B4._%D0%9F%D0%BB%D0%BE%D1%89%D0%B0%D0%B4%D1%8C-%D0%A0%D0%B5%D0%B3%D0%B8%D1%81%D1%82%D0%B0%D0%BD.jpg | Регистан ночью, Самарканд | Kraftabbas, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/38/Sher-Dor_Madrasa_02.jpg/1280px-Sher-Dor_Madrasa_02.jpg | Медресе Шердор | Bgag, CC0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/c/c9/Kalan_Minaret_02.jpg/1280px-Kalan_Minaret_02.jpg | Минарет Калян, Бухара | Bgag, CC0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/37/Tilya-Kori_Madrasa_01.jpg/1280px-Tilya-Kori_Madrasa_01.jpg | Медресе Тилля-Кари | Bernard Gagnon, CC0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/46/Registan_01.jpg/1280px-Registan_01.jpg | Площадь Регистан | Bernard Gagnon, CC0"
            ]),

        new("Озеро Искандеркуль", "Таджикистан", 390m, 14, 18, 3, null,
            ["Бирюзовое озеро в Фанских горах, связанное с легендой об Александре Македонском, — всего в трёх часах от Душанбе.",
             "Короткое путешествие на выходные: горные тропы, водопад, ночь у озера и чистейший воздух на высоте 2200 метров."],
            ["Бирюзовое озеро Искандеркуль в кольце гор",
             "Водопад «Фан-Ниагара» высотой 38 м",
             "Тоннель Анзоб и дорога через Гиссарский хребет",
             "Ужин у костра и звёздное небо"],
            ["День 1 | Дорога в горы | Выезд из Душанбе, перевал Анзоб, заселение у озера, закат.",
             "День 2 | Озеро и водопад | Треккинг вокруг озера, водопад «Фан-Ниагара», Змеиное озеро.",
             "День 3 | Возвращение | Утро у воды, возвращение в Душанбе."],
            ["Трансфер на внедорожнике", "Проживание в гостевом доме у озера", "Полный пансион", "Гид по треккингу"],
            ["Личное снаряжение", "Конные прогулки"],
            [
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/3b/Tajikistan_Fan-Mountains_-_landscape_11.jpg/1280px-Tajikistan_Fan-Mountains_-_landscape_11.jpg | Фанские горы | Шухрат Саъдиев, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/c/cd/Kulikalon_Lake_and_Fann_Mountains.jpg/1280px-Kulikalon_Lake_and_Fann_Mountains.jpg | Озеро Куликалон, Фанские горы | Adam Harangozó, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/72/Trees_at_Kulikalon_Lake.jpg/1280px-Trees_at_Kulikalon_Lake.jpg | Берег озера Куликалон | Adam Harangozó, CC BY-SA 4.0",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/af/Stream_on_Fann_Mountains%2C_Tajikistan.jpg/1280px-Stream_on_Fann_Mountains%2C_Tajikistan.jpg | Горный ручей в Фанских горах | Adam Harangozó, CC BY-SA 4.0"
            ])
    ];
}

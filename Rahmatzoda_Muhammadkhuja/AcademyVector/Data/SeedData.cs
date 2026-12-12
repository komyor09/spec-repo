using AcademyVector.Models;

namespace AcademyVector.Data;

/// <summary>
/// Создаёт базу и наполняет её демо-данными.
/// </summary>
public static class SeedData
{
    /// <summary>Создаёт файл базы, если его нет, и заполняет пустую базу.</summary>
    public static void EnsureCreated(AcademyContext db)
    {
        db.Database.EnsureCreated();

        if (!db.Courses.Any())
            Fill(db);
    }

    /// <summary>Удаляет базу целиком и создаёт заново с демо-данными.</summary>
    public static void Reset(AcademyContext db)
    {
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        Fill(db);
    }

    private static void Fill(AcademyContext db)
    {
        // ---------- Преподаватели ----------
        var alexey = new Instructor("Алексей Волков", "a.volkov@vector-academy.ru",
            "Ведущий архитектор .NET", "C# · .NET 8 · ООП", 12);
        var elena = new Instructor("Елена Соколова", "e.sokolova@vector-academy.ru",
            "Дизайн-директор", "UI/UX · дизайн-системы", 9);
        var dmitry = new Instructor("Дмитрий Морозов", "d.morozov@vector-academy.ru",
            "Руководитель аналитики", "SQL · Python · A/B-тесты", 10);
        var irina = new Instructor("Ирина Белова", "i.belova@vector-academy.ru",
            "Директор по маркетингу", "Growth · юнит-экономика", 8);

        // ---------- Группы ----------
        var dotnetGroup = new StudyGroup("ПИ-26-1 · Разработка на C#", alexey);
        var designGroup = new StudyGroup("ДС-26-2 · Продуктовый дизайн", elena);
        var analyticsGroup = new StudyGroup("АН-26-3 · Аналитика и рост", dmitry);

        // ---------- Студенты ----------
        var ivan = new Student("Иван Петров", "i.petrov@student.vector.ru", dotnetGroup, 460);
        var maria = new Student("Мария Кузнецова", "m.kuznetsova@student.vector.ru", designGroup, 390);
        var artem = new Student("Артём Смирнов", "a.smirnov@student.vector.ru", dotnetGroup, 245);
        var olga = new Student("Ольга Новикова", "o.novikova@student.vector.ru", analyticsGroup, 410);
        var nikita = new Student("Никита Лебедев", "n.lebedev@student.vector.ru", analyticsGroup, 165);
        var anna = new Student("Анна Фёдорова", "a.fedorova@student.vector.ru", designGroup, 280);
        var maxim = new Student("Максим Егоров", "m.egorov@student.vector.ru", dotnetGroup, 195);
        var pavel = new Student("Павел Николаев", "p.nikolaev@student.vector.ru", null, 150);

        db.AddRange(alexey, elena, dmitry, irina);
        db.AddRange(dotnetGroup, designGroup, analyticsGroup);
        db.AddRange(ivan, maria, artem, olga, nikita, anna, maxim, pavel);

        // ---------- Курс 1: ООП на C# ----------
        var csharp = new Course("Объектно-ориентированное программирование на C#", "IT и разработка", "Средний",
            "Инкапсуляция, наследование, полиморфизм, интерфейсы и работа с базой через EF Core.",
            alexey, 14900, 36);

        var cs1 = csharp.AddModule("Модуль 1. Классы и инкапсуляция");
        cs1.AddActivity(new Lesson("Инкапсуляция и защита состояния объекта", 28,
            "Состояние объекта меняется только через его методы. Свойства делаем с private set, " +
            "а проверки ставим в конструктор и методы — тогда объект не может стать некорректным."));
        cs1.AddActivity(new Lesson("Абстрактные классы и наследование", 34,
            "Абстрактный класс задаёт общий контракт и общий код. Создать его экземпляр нельзя — " +
            "только наследника, например Student или Instructor от Person."));
        cs1.AddActivity(new Quiz("Проверка: инкапсуляция и абстракция", 60, 120, new List<QuizQuestion>
        {
            new("Какой сеттер позволяет менять свойство только внутри класса?",
                new List<string> { "public set", "private set", "init" }, 1,
                "private set разрешает изменение только внутри самого класса."),
            new("Можно ли написать new Person(), если Person — абстрактный класс?",
                new List<string> { "Да", "Нет, только new для наследника", "Только через static-метод" }, 1,
                "Абстрактный класс нельзя создать напрямую — только его неабстрактного наследника.")
        }));
        cs1.AddActivity(new Assignment("Иерархия учебных активностей",
            "Создайте абстрактный класс Activity и наследников Lesson, Quiz, Assignment с переопределённым Describe()."));

        var cs2 = csharp.AddModule("Модуль 2. Полиморфизм и интерфейсы");
        cs2.AddActivity(new Lesson("Полиморфизм и virtual/override", 32,
            "Список базового типа может хранить объекты разных наследников. При вызове Describe() " +
            "выполняется версия метода фактического класса объекта — без if и switch по типу."));
        cs2.AddActivity(new Lesson("Интерфейсы", 30,
            "Интерфейс описывает, что объект умеет делать, не говоря как. Один класс может реализовать " +
            "несколько интерфейсов, а разные несвязанные классы — один и тот же интерфейс."));
        cs2.AddActivity(new Quiz("Итоговый тест по полиморфизму", 60, 140, new List<QuizQuestion>
        {
            new("Какое ключевое слово переопределяет виртуальный метод в наследнике?",
                new List<string> { "new", "override", "virtual" }, 1,
                "override заменяет реализацию virtual- или abstract-метода базового класса.")
        }));

        // ---------- Курс 2: UI/UX ----------
        var uiux = new Course("Системный UI/UX-дизайн", "Дизайн", "Средний",
            "Сетки, типографика, контраст и компонентные библиотеки.",
            elena, 12500, 28);

        var ux1 = uiux.AddModule("Модуль 1. Сетка и иерархия");
        ux1.AddActivity(new Lesson("Правило 60-30-10 и поверхности тёмной темы", 25,
            "Глубина в тёмных интерфейсах создаётся разницей яркости поверхностей, а не тяжёлыми тенями."));
        ux1.AddActivity(new Lesson("Типографика чисел в таблицах", 22,
            "Табличные цифры (tabular-nums) не дают столбцам «дрожать» при изменении значений."));
        ux1.AddActivity(new Quiz("Основы дизайн-систем", 50, 100, new List<QuizQuestion>
        {
            new("Что делает tabular-nums?", new List<string> { "Делает цифры жирными", "Делает цифры одинаковой ширины" }, 1,
                "Табличные цифры имеют одинаковую ширину, поэтому колонки ровные.")
        }));
        ux1.AddActivity(new Assignment("Аудит карточки курса",
            "Предложите 3 улучшения визуальной иерархии карточки курса и приложите ссылку на макет."));

        // ---------- Курс 3: SQL-аналитика ----------
        var analytics = new Course("Продуктовая и SQL-аналитика", "Аналитика", "Средний",
            "Оконные функции, когортный анализ и A/B-тесты.",
            dmitry, 16900, 32);

        var an1 = analytics.AddModule("Модуль 1. Продвинутый SQL");
        an1.AddActivity(new Lesson("Оконные функции OVER и PARTITION BY", 30,
            "Оконные функции считают агрегаты по группе строк, не схлопывая сами строки, как GROUP BY."));
        an1.AddActivity(new Lesson("Когортный анализ удержания", 28,
            "Пользователей группируют по неделе старта и смотрят, какая доля возвращается в следующие недели."));
        an1.AddActivity(new Quiz("Тест: SQL", 50, 110, new List<QuizQuestion>
        {
            new("Чем оконная функция отличается от GROUP BY?",
                new List<string> { "Не уменьшает количество строк", "Работает только с датами" }, 0,
                "Оконная функция добавляет значение к каждой строке, а не сворачивает их.")
        }));
        an1.AddActivity(new Assignment("Когортный SQL-отчёт",
            "Напишите запрос расчёта удержания студентов по неделям после записи на курс."));

        // ---------- Курс 4: Маркетинг (бесплатный) ----------
        var marketing = new Course("Цифровой маркетинг и юнит-экономика", "Маркетинг", "Начальный",
            "Воронка привлечения, CAC и LTV, гипотезы роста.",
            irina, 0, 16);

        var mk1 = marketing.AddModule("Модуль 1. Метрики привлечения");
        mk1.AddActivity(new Lesson("LTV и CAC на практике", 20,
            "Канал окупается, если доход с клиента за всё время (LTV) заметно больше стоимости его привлечения (CAC)."));
        mk1.AddActivity(new Lesson("Сквозная воронка", 22,
            "Смотрим, на каком шаге между просмотром каталога и оплатой теряется больше всего людей."));
        mk1.AddActivity(new Quiz("Контроль по юнит-экономике", 50, 90, new List<QuizQuestion>
        {
            new("Когда рекламный канал окупается?", new List<string> { "LTV > CAC", "CAC > LTV" }, 0,
                "Доход с клиента должен превышать стоимость его привлечения.")
        }));

        db.AddRange(csharp, uiux, analytics, marketing);

        // ---------- Вебинары (относительно сегодняшней даты, чтобы всегда были "предстоящие") ----------
        var today = DateTime.Today;
        db.AddRange(
            new Webinar("Разбор ООП и SOLID", csharp, alexey, today.AddDays(2).AddHours(16), today.AddDays(2).AddHours(17.5), "https://meet.vector-academy.ru/oop"),
            new Webinar("Токены дизайн-систем", uiux, elena, today.AddDays(3).AddHours(14), today.AddDays(3).AddHours(15), "https://meet.vector-academy.ru/tokens"),
            new Webinar("Когортный анализ на практике", analytics, dmitry, today.AddDays(4).AddHours(15), today.AddDays(4).AddHours(16.5), "https://meet.vector-academy.ru/cohorts"));

        // ---------- Обращения гостей ----------
        db.AddRange(
            new Inquiry("Виктор Соколов", "v.sokolov@corp-it.ru", "Хотим обучить команду из 8 бэкенд-разработчиков. Есть корпоративные тарифы?"),
            new Inquiry("Алина Громова", "alina.g@mail.ru", "Есть базовый опыт в Excel. С какого курса лучше начать аналитику?"));

        // Первое сохранение: здесь появляются Id у уроков и курсов
        db.SaveChanges();

        // ---------- Записи на курсы, оплаты и прогресс ----------
        Enroll(db, ivan, csharp, lessonsDone: 4);   // курс пройден целиком → будет сертификат
        Enroll(db, ivan, analytics, lessonsDone: 1);
        Enroll(db, maria, uiux, lessonsDone: 2);
        Enroll(db, artem, csharp, lessonsDone: 2);
        Enroll(db, olga, analytics, lessonsDone: 2);
        Enroll(db, anna, uiux, lessonsDone: 1);
        Enroll(db, maxim, csharp, lessonsDone: 1);
        Enroll(db, pavel, marketing, lessonsDone: 1);

        // Заявки, ждущие подтверждения преподавателем
        db.AddRange(
            new Payment(nikita, analytics, PaymentStatus.Pending),
            new Payment(maxim, uiux, PaymentStatus.Pending));

        // ---------- Домашние задания ----------
        var csHw = csharp.GetActivities<Assignment>()[0];
        var uxHw = uiux.GetActivities<Assignment>()[0];
        var anHw = analytics.GetActivities<Assignment>()[0];

        var hw1 = new Homework(ivan, csHw, "Сделал абстрактный Activity и три наследника с override Describe().", "https://github.com/ivan-petrov/activities");
        hw1.Review(true, 95, "Отличная иерархия.");
        var hw2 = new Homework(artem, csHw, "Добавил классы уроков и тестов, Describe пока не переопределён.", "");
        hw2.Review(false, 60, "Переопредели Describe() в каждом наследнике.");
        var hw3 = new Homework(maria, uxHw, "Проверила контраст карточек и выровняла типографику.", "https://figma.com/file/maria-audit");
        var hw4 = new Homework(olga, anHw, "Запрос с DENSE_RANK и разбивкой по неделям старта.", "https://github.com/olga-n/cohorts");
        db.AddRange(hw1, hw2, hw3, hw4);

        db.SaveChanges();
    }

    private static void Enroll(AcademyContext db, Student student, Course course, int lessonsDone)
    {
        db.Add(new Payment(student, course, PaymentStatus.Paid));

        var enrollment = new Enrollment(student, course);
        db.Add(enrollment);
        db.SaveChanges(); // нужен Id записи для номера сертификата

        foreach (var lesson in course.GetActivities<Lesson>().Take(lessonsDone))
            enrollment.CompleteLesson(lesson);
    }
}

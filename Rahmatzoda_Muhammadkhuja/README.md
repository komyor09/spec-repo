# Академия Вектор — платформа онлайн-курсов (ООП на C# / .NET 8)

Консольное приложение по предмету «Объектно-ориентированное программирование на C#».
Данные хранятся в PostgreSQL через **Entity Framework Core** (провайдер Npgsql) — это единственная внешняя библиотека.

## Запуск

Нужны .NET 8 SDK и запущенный PostgreSQL.

1. Откройте `AcademyVector/Data/AcademyContext.cs` и поправьте строку подключения
   (`Username` и `Password` — от вашего PostgreSQL):
   ```
   Host=localhost;Port=5432;Database=academy;Username=postgres;Password=postgres
   ```
2. Запустите:
   ```bash
   dotnet run --project AcademyVector
   ```

Создавать базу вручную не нужно: при первом запуске EF Core сам создаст базу `academy`
со всеми таблицами и заполнит её демо-данными. Пункт главного меню «Сбросить базу»
удаляет базу и создаёт её заново (у пользователя должны быть права на CREATE/DROP DATABASE —
у `postgres` они есть).

## Структура

```
AcademyVector/
├── Program.cs              — точка входа
├── Models/                 — классы предметной области
│   ├── People.cs           — Person (abstract) → Student, Instructor; StudyGroup
│   ├── Activities.cs       — Activity (abstract) → Lesson, Quiz, Assignment; QuizQuestion
│   ├── Course.cs           — Course, CourseModule
│   ├── Learning.cs         — Enrollment, QuizResult, Homework
│   ├── Other.cs            — Payment, Webinar, Inquiry
│   ├── IDescribable.cs     — интерфейс «умеет описать себя»
│   └── DomainException.cs  — ошибка бизнес-правила
├── Data/
│   ├── AcademyContext.cs   — DbContext (EF Core + PostgreSQL)
│   └── SeedData.cs         — демо-данные
├── Services/
│   ├── StudentService.cs   — запись на курс, уроки, тесты, ДЗ
│   └── TeacherService.cs   — курсы, проверка ДЗ, вебинары, заявки, группы
└── UI/
    ├── Menu.cs             — базовый класс меню
    ├── MainMenu.cs, GuestMenu.cs, StudentMenu.cs, TeacherMenu.cs
    └── ConsoleUi.cs        — ввод/вывод в консоли
```

## Где какие принципы ООП

**Инкапсуляция.** У всех свойств сущностей `private set`. Состояние меняется только через методы,
которые проверяют данные: `Student.AddPoints`, `Enrollment.CompleteLesson`, `Homework.Review`,
`Payment.Confirm` и т.д. Некорректные данные сразу дают `DomainException`.

**Абстракция и наследование.**
- `Person` — абстрактный класс с общими `FullName`, `Email` и проверками; наследники `Student` и `Instructor`.
- `Activity` — абстрактная учебная активность; наследники `Lesson`, `Quiz`, `Assignment`.
- `Menu` — абстрактное меню: цикл, вывод пунктов и обработку ошибок пишем один раз, наследники только добавляют пункты.

**Полиморфизм.** Абстрактные члены `Role`, `Kind`, `RewardPoints`, `Describe()` переопределяются в наследниках.
Например, баллы за урок, тест и ДЗ считаются через один и тот же `activity.RewardPoints`, без `if`/`switch` по типу.
Пункт меню «Демонстрация полиморфизма» складывает студентов, преподавателей, уроки, тесты, курсы и вебинары
в один `List<IDescribable>` и вызывает у каждого `Describe()`.

**Интерфейс.** `IDescribable` реализуют несвязанные наследованием классы (`Person`, `Activity`, `Course`, `Webinar`).

**Наследование в базе.** EF Core сохраняет иерархии по схеме TPH: все `Person` лежат в одной таблице `People`,
все `Activity` — в таблице `Activities`, а тип хранится в колонке `Discriminator`.

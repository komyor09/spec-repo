namespace AcademyVector.Models;

/// <summary>
/// Всё, что умеет кратко описать себя одной строкой.
/// Реализуют: Person (и наследники), Activity (и наследники), Course, Webinar.
/// </summary>
public interface IDescribable
{
    string Describe();
}

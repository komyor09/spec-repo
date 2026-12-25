namespace LibrarySystem;

/// <summary>Где и как сохраняются данные библиотеки.</summary>
public interface ILibraryStorage
{
    void Save(Library library);
    bool Load(Library library);
}

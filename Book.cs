using System;

//Опишите класс Book со свойствами «Название», «Автор», «Год издания» и «Жанр».
//Предусмотрите проверку данных: название и автор не могут быть пустыми, год — не больше текущего.

public enum Genre
	{
        Fantasy,
        ScienceFiction,
        Horror,
        Biography,
        Detective
    }
public static class GenreExtensions
{
    private static readonly Dictionary<Genre, string> GenreNames = new()
    {
        { Genre.Fantasy, "Фэнтези" },
        { Genre.ScienceFiction, "Научная фантастика" },
        { Genre.Horror, "Хоррор" },
        { Genre.Biography, "Биография" },
        { Genre.Detective, "Детектив" }
    };

    public static string GenreToRussian(this Genre genre) => GenreNames[genre];
}
public class Book
{
	private string name;
	private string author;
	private int yearOfPublication;
    private int currentYear = DateTime.Now.Year;
    private Genre genre;

    public string Name
    {
        get => name;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                name = value;
        }
    }

public string Author
    {
        get => author;
        set
        { if (!string.IsNullOrWhiteSpace(value))
                author = value;
        }
    }

    public int YearOfPublication
    {
        get => yearOfPublication;
        set
        {
            if (value > 0 && value <= currentYear)
                yearOfPublication = value;
        }
    }
    public Genre Genre { get; set; }
}

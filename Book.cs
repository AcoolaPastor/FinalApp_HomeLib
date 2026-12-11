using System;

//Опишите класс Book со свойствами «Название», «Автор», «Год издания» и «Жанр».
//Предусмотрите проверку данных: название и автор не могут быть пустыми, год — не больше текущего.
namespace BookLibrary
{
    public enum Genre
    {
        Фэнтези,
        Научпоп,
        Хоррор,
        Биография,
        Детектив
    }


    public class Book
    {
        private string name = "";
        private string author = "";
        private int yearOfPublication;
        private Genre genre;
        //private int currentYear = DateTime.Now.Year;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не должно быть пустым!");
                name = value;
            }
        }

        public string Author
        {
            get => author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя автора не должно быть пустым!");
                author = value;
            }
        }

        public int YearOfPublication
        {
            get => yearOfPublication;
            set
            {
                if (value <= 0 || value > DateTime.Now.Year)
                    throw new ArgumentException($"Год должен быть от 1 до {DateTime.Now.Year}.");
                yearOfPublication = value;
            }
        }
        public Genre Genre
        {
            get => genre;
            set
            {
                if (!Enum.IsDefined(value))
                    throw new ArgumentException("Такого жанра не существует!");
                genre = value;
            }
        }
    }
}
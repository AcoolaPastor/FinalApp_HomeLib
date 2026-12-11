using System;
using System.Collections.Generic;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;

//Программа выводит меню и выполняет команды, пока пользователь не выберет выход: добавить книгу, удалить книгу по названию, показать все книги
//Добавьте в меню поиск книг по автору и по жанру, вывод списка, отсортированного по году издания, и статистику — сколько книг каждого жанра. Реализуйте их запросами LINQ.
namespace BookLibrary
{
    static public class Menu
    {
        static public void MainMenuPrint()
        {
            Console.WriteLine("Вы в главном меню.");
            Help();
        }
        static public void Help()
        {
            Console.WriteLine("Доступные команды:\n" +
                "add - Добавить книгу\n" +
                "del [Имя] - Удалить книгу по названию\n" +
                "show - Показать все книги\n" +
                "find [Автор/Жанр] - Поиск книги по автору или жанру\n" +
                "stat - Показать статистику\n" +
                "exit - Выйти из программы");
        }

        public static void Run()
        {
            while (true)
            {
                Console.Write("> ");
                //string input == null ? "exit" : input;
                string input = Console.ReadLine() ?? "exit";
                string[] words = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 0) continue;

                string command = words[0].ToLower();
                string? argument = words.Length > 1 ? words[1].Trim() : null;



                try
                {
                    switch (words[0])
                    {
                        case "help": Help(); break;
                        case "add": AddBook(); break;
                        case "del": RemoveBook(words[1]); break;
                        case "show": ShowBooks(); break;
                        case "find": FindBooks(words[1]); break;
                        case "stat": ShowStat(); break;
                        case "exit": return;
                        default: PrintError($"неизвестная команда \"{command}\". Введите help."); break;
                    }
                }
                catch
                {
                    PrintError("введите аргумент после команды.");
                }
            }
        }

        private static void ShowStat()
        {
            Console.WriteLine(" Количество книг по жанрам:");
            foreach (var i in CountBooksByAllGenres())
            {
                Console.WriteLine($" {i.Key}: {i.Value}");
            }
        }
        private static Dictionary<Genre, int> CountBooksByAllGenres()
        {
            return Enum.GetValues<Genre>()
                .ToDictionary(d => d, d => Biblioteca.books.Count(b => b.Genre == d));

        }

        private static void FindBooks(string argument)
        {
            List<Book> foundBooks = Biblioteca.books
                .Where(b => b.Author.Contains(argument)
                || b.Genre.ToString().Contains(argument)).ToList();

            if (foundBooks.Count == 0)
                PrintError("книги не найдены.");
            else
                PrintBooks(foundBooks);

        }

        private static void AddBook()
        {
            Console.WriteLine(" Введите название книги:");
            Console.Write(">> ");
            string name = Console.ReadLine() ?? "";

            Console.WriteLine(" Введите имя автора:");
            Console.Write(">> ");
            string author = Console.ReadLine() ?? "";

            Console.WriteLine(" Введите год издания:");
            Console.Write(">> ");
            int year;
            try
            {
                year = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                PrintError("некорректный формат даты!");
                return;
            }
            Console.WriteLine(" Введите жанр из следующих:\n Фэнтези, Научпоп, Хоррор, Биография, Детектив");
            Console.Write(">> ");
            string genreInput = Console.ReadLine() ?? "";
            if (!Enum.TryParse<Genre>(genreInput, true, out Genre genreInputClear))
            {
                //throw new ArgumentException("Такого жанра не существует!");
                PrintError("такого жанра не существует!");
                return;
            }

            //ВЫПИСЫВАЕТСЯ ТОЛЬКО ПЕРВАЯ ОШИБКА, для нескольких одновременно требуется предварительная валидация до создания объекта, я оставил так, так как все равно все стопанется 
            try
            {
                Book book = new Book
                {
                    Name = name,
                    Author = author,
                    YearOfPublication = year,
                    Genre = genreInputClear
                };
                Biblioteca.books.Add(book);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Книга \"{name}\" успешно добавлена!");
                Console.ResetColor();
            }
            catch (ArgumentException ex)
            {
                PrintError(ex.Message);
            }
        }
        private static void ShowBooks()
        {
            List<Book> sortedBooks = Biblioteca.books.OrderBy(b => b.YearOfPublication).ToList();
            PrintBooks(sortedBooks);
        }

        private static void RemoveBook(string? argument)
        {
            if (argument == null)
                return;
            int removedCount = Biblioteca.books.RemoveAll(x => x.Name.Contains(argument));

            if (removedCount == 0)
                PrintError("книги не найдены.");
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Книга \"{argument}\" успешно удалена!");
                Console.ResetColor();

            }
        }




        //ОШИБКИ ТУТ ↓↓↓↓↓↓↓↓
        private static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: {message}");
            Console.ResetColor();
        }
        private static void PrintBook(Book book)
        {
            Console.WriteLine($"Название: {book.Name}, Автор: {book.Author}, " +
                              $"Год издания: {book.YearOfPublication}, Жанр: {book.Genre.ToString()}");
        }
        private static void PrintBooks(IEnumerable<Book> books)
        {
            foreach (Book book in books)
            {
                PrintBook(book);
            }
        }
    }
}
using System;
using static System.Net.Mime.MediaTypeNames;

//Программа выводит меню и выполняет команды, пока пользователь не выберет выход: добавить книгу, удалить книгу по названию, показать все книги
//Добавьте в меню поиск книг по автору и по жанру, вывод списка, отсортированного по году издания, и статистику — сколько книг каждого жанра. Реализуйте их запросами LINQ.

static public class Menu
{
	static public void MainMenuPrint()
	{
		Console.WriteLine("Вы в главном меню.\n");
        Help();
	}
    static public void Help()
    {
        Console.WriteLine("Доступные команды:\n " +
            "add - Добавить книгу\n " +
            "del [Имя] - Удалить книгу по названию\n " +
            "show - Показать все книги\n " +
            "exit - Выйти из программы\n" +
            "find - Поиск книги (выйдет в подпрограмму)\n" +
            "exit - Выйти");
    }

    public static void Run()
    {
        while (true)
        {
            Console.Write("> ");
            string input = Console.ReadLine() ?? "exit";
            string[] words = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) continue;

            string command = words[0].ToLower();
            string? argument = words.Length > 1 ? words[1].Trim() : null;


            switch (words[0])
            {
                case "help": Help(); break;
                case "add": AddBook(); break;
                case "del": RemoveBook(words[1]); break;
                case "show": ShowBooks(); break;
                case "find": FindBooks(words[1]); break;
                case "exit": return;
                default: PrintError($"неизвестная команда \"{command}\". Введите help."); break;
            }
        }
    }

    private static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {message}");
        Console.ResetColor();
    }
    private static void FindBooks(string argument)
    {
        throw new NotImplementedException();
    }

    private static void AddBook()
    {
        throw new NotImplementedException();
    }
    private static void ShowBooks()
    {
        throw new NotImplementedException();
    }

    private static void RemoveBook(string? argument)
    {
        //Запрос в List<Book> по ключу Name, если возвращает ошибку то присваиваем NULL 
        while(string.IsNullOrWhiteSpace(argument))
        {
            Console.Write("Введите корректное имя книги");
            argument = Console.ReadLine();
        }
    }


}

using System;

namespace BookLibrary
{
    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            //List<Book> books = new List<Book>();
            //books.Add(book);

            //book.Name = "The Hobbit";
            //book.Author = "J.R.R. Tolkien";
            //book.YearOfPublication = 1937;
            //Console.WriteLine($"Book Name: {book.Name}");
            //Console.WriteLine($"Author: {book.Author}");
            //Console.WriteLine($"Year of Publication: {book.YearOfPublication}");

            Menu.MainMenuPrint();
            Menu.Run();
        }
    }
}
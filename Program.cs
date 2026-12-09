using System;

namespace BookLibrary
{
    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            Menu.MainMenuPrint();
            Menu.Run();

        }
    }
}
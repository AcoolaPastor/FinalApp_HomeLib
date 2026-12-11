using System;

namespace BookLibrary
{
    class Program
    {
        static void Main(string[] args)
        {
            Biblioteca.LoadBooks("../../../Library.json");
            
            Menu.MainMenuPrint();
            Menu.Run();

            Biblioteca.SaveBooks("../../../Library.json");
        }
    }
}
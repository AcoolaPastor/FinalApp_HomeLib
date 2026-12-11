using System;

namespace BookLibrary
{
    class Program
    {
        static void Main(string[] args)
        {
            //достать из JSON
            Menu.MainMenuPrint();
            Menu.Run();
            //упаковать в JSON
        }
    }
}
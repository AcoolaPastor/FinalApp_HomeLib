using System;
using System.Text.Json;


namespace BookLibrary
{
    public static class Biblioteca
    {
        public static List<Book> books = new List<Book>()
    {
        new Book()
        {
            Name = "120 дней содома",
            Author = "Маркиз де Сад",
            YearOfPublication=1785,
            Genre = Genre.Научпоп
        },

        new Book()
        {
            Name = "Труды Платона",
            Author = "Платон",
            YearOfPublication=56,
            Genre = Genre.Биография
        }
    };


    }
}
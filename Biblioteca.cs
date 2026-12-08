using System;

public static class Biblioteca
{
	public static List<Book> books = new List<Book>()
	{
		new Book()
		{
			Name = "120 дней содома",
			Author = "Маркиз де Сад",
			YearOfPublication=1785,
			Genre = Genre.ScienceFiction
		}
	};

}

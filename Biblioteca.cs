using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;


namespace BookLibrary
{
    public static class Biblioteca
    {
        //private static string path = "Library.json";
        public static List<Book> books = new();
        static JsonSerializerOptions options = new JsonSerializerOptions()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
            Converters = { new JsonStringEnumConverter() }

        };

        public static void LoadBooks(string path)
        {
            if (!File.Exists(path))
            {
                books = new List<Book>();
                return;
            }

            try
            {
                //using (StreamReader sr = new StreamReader(path))
                //{
                //    string json = sr.ReadToEnd();
                //}
                string json = File.ReadAllText(path);
                books = JsonSerializer.Deserialize<List<Book>>(json, options) ?? new List<Book>();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
                books = new List<Book>();
                return;
            }
        }


        public static void SaveBooks(string path)
        {
            //using (StreamWriter sw= new StreamWriter(path))
            File.WriteAllText(path, JsonSerializer.Serialize(books, options));
        }
    }
}
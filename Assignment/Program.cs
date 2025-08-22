using static System.Reflection.Metadata.BlobBuilder;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book
                ("1", "C# book", ["aya","mai"] , DateTime.Now, 120);
            // Console.WriteLine(book.ToString());
            //   Console.WriteLine();
            // Console.WriteLine( BookFunctions.GetAuthors(book));

            List<Book> booksList = new List<Book>()
            {
            new Book("123-ABC", "C# Basics", new string[] { "Alice" }, new DateTime(2020, 5, 1), 49.99m),
            new Book("456-DEF", "OOP in C#", new string[] { "Bob", "Charlie" }, new DateTime(2021, 3, 15), 59.99m),
            new Book("789-GHI", "LINQ Guide", new string[] { "Diana" }, new DateTime(2022, 10, 10), 39.99m)
        };
            Console.WriteLine("========================Authors====================");
            LibraryEngin.ProcessBooks(booksList, BookFunctions.GetAuthors);
            Console.WriteLine("========================Prices====================");
            LibraryEngin.ProcessBooks(booksList, BookFunctions.GetPrice);
            Console.WriteLine("========================Title====================");
            LibraryEngin.ProcessBooks(booksList, BookFunctions.GetTitle);
            Console.WriteLine("========================Publication Date====================");
            LibraryEngin.ProcessBooks(booksList, BookFunctions.GetpublicationDate);

            Console.WriteLine("---------------------------All Books******************************************");
            foreach(Book book1 in booksList)
            {
                Console.WriteLine(book1);
            }
        }

    }
}

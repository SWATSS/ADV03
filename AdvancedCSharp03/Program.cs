using AdvancedCSharp03.Class;

namespace AdvancedCSharp03
{
    internal class Program
    {
        static List<Book> CreateBooks()
        {
            return new List<Book>
        {
            new Book("123", "C# Basics", new[] { "Ibrahim Taalab" }, new DateTime(2020, 1, 1), 199.99m),
            new Book("245", "Advanced C#", new[] { "Ahmed", "Mohammed" }, new DateTime(2022, 5, 10), 299.99m)
        };
        }
        static void Main(string[] args)
        {
            var books = CreateBooks();

            Console.WriteLine("User Defined Delegate Datatype:");
            LibraryEngine.ProcessBooks(books, new Func<Book, string>(BookFunctions.GetTitle));

            Console.WriteLine("\nBCL Delegate (Func<Book, string>):");
            LibraryEngine.ProcessBooks(books, new Func<Book, string>(BookFunctions.GetAuthors));

            Console.WriteLine("\nAnonymous Method (GetISBN):");
            LibraryEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });

            Console.WriteLine("\nLambda Expression (GetPublicationDate):");
            LibraryEngine.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());


        }
    }
}

using static Assigment03Delegates.Book;

namespace Assigment03Delegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            //Book book = new Book("1255858gg", "Giza", ["tkwgr","rger"], new DateTime (2044,5,5),15m);
            //Console.WriteLine(book.ToString());
            //Console.WriteLine(BookFunctions.GetTitle(book));
            //Console.WriteLine(BookFunctions.GetAuthors(book));
            //Console.WriteLine(BookFunctions.GetPrice(book));
            #endregion
            #region q2
          //  var books = new List<Book> { new Book { ISBN = "1255858gg", Title = "Giza", Authors = ["tkwgr", "rger"], publicationDate = new DateTime(2044, 5,5 ) },
          //new Book   { ISBN = "1255858gg", Title = "Giza", Authors = ["tkwgr", "rger"], publicationDate = new DateTime(2044, 5, 5) }};

          //  LibraryEngine.processBooks(books, delegate (Book b) { return b.ISBN; });
          // LibraryEngine.processBooks(books , b => b.publicationDate.ToString("yyyy-mm-dd"));
            #endregion
        }
    }
}

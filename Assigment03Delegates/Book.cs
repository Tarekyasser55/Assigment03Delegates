using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03Delegates;

//q1
public  class Book
{public string ISBN { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public DateTime publicationDate { get; set; }
    public decimal price { get; set; }
    public Book(string iSBN, string title, string[] authors, DateTime publicationDate, decimal price)
    {
        ISBN = iSBN;
        Title = title;
        Authors = authors;
        this.publicationDate = publicationDate;
        this.price = price;
    }

    public override string ToString()
    {
        return $"ISBN={ISBN},Title={Title},Authors={Authors},publicationDate={publicationDate},price={price}";
    }

    public class  BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }
        public static string GetAuthors(Book B)
        {
            if (B == null)
                return string.Empty;
            return string.Join(';',B.Authors);
        }
        public static string GetPrice(Book B)
        {
            return B.price.ToString("F2");
        }

    }

}
public delegate string BookDelegate(Book b);
 public static  class LibraryEngine
{
    public static void processBooks(List<Book> blist, BookDelegate fptr)
    {
        foreach (Book book in blist)
        {
            Console.WriteLine(fptr(book));
        }
    }
    public static void processBooks(List<Book> blist, Func<Book,String> fptr)
    {
        foreach (Book book in blist)
        {
            Console.WriteLine(fptr(book));
        }
    }
}


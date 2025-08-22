using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class BookFunctions
    {
        public static string GetTitle(Book book)
        {

            if (book == null) return "";
            else if (book.Title == null) return "not exist";
            return book.Title;
        }


        public static string GetAuthors(Book book)
        {
            StringBuilder authors=new StringBuilder("[");
            if (book == null) return "";
            else if (book.Authors == null) return "not exist";
            else if (book.Authors.Length == 0) return "not exist";
            for(int i=0; i<book.Authors.Length-1;i++)
            {
                if (book.Authors[i] != null)
                {
                    authors.Append($"{book.Authors[i]}, ");
                }
            }
            if (book.Authors[book.Authors.Length-1] != null)
            {
                authors.Append($"{book.Authors[book.Authors.Length - 1]}");
            }
            if (authors.Length == 1)
                return "Not Exist";
            authors.Append(']');
            return authors.ToString();
        }



        public static string GetPrice(Book book)
        {
            if (book == null) return "Not Exist";
            

            return string.Format("{0:c}",book.Price);
        }
        public static string GetpublicationDate(Book book)
        {
            if (book == null) return "Not Exist";
            if (book.PublicationDate.Equals(DateTime.MinValue)) return "Not Exist";
            DateTime date=book.PublicationDate;

            return book.PublicationDate.ToString("dd/MM/yyyy");
        }
    }
}

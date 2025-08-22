using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class LibraryEngin
    {
        public  delegate string BookFunctionsDelegate(Book book);
        //public static void ProcessBooks(List<Book>bList, BookFunctionsDelegate fPtr)
        //{
        //    if(bList==null || bList.Count<=0) return;
        //    foreach (Book book in bList)
        //    {
        //        if (book != null)
        //            Console.WriteLine(fPtr.Invoke(book));
        //    }

        //}
        public static void ProcessBooks(List<Book> bList, Func<Book, string> fPtr)
        {
            if (bList == null || bList.Count <= 0) return;
            foreach (Book book in bList)
            {
                if (book != null)
                    Console.WriteLine(fPtr.Invoke(book));
            }

        }

    }
}

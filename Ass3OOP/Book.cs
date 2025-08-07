using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass3OOP
{
    internal class Book
    {
        #region part 5
        public string Title { get; set; }
        public string Aurhor { get; set; }
        public string ISBN { get; set; }
        public Book(string title,string author,string isbn) {
        Title = title;
            Aurhor = author;
            ISBN = isbn;
    
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Author: {Aurhor}, ISBN: {ISBN}");
        }

    }
    class EBook : Book
    {
       

        public double FileSize { get; set; }
        public EBook(string title, string author, string isbn,double FileSize) : base(title, author, isbn)
        {
            this.FileSize = FileSize;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"FileSize ={FileSize}");
        }

    }
     class PrintedBook : Book
    {
        public int PageCount { get; set; }

        public PrintedBook(string title, string author, string isbn, int pageCount)
            : base(title, author, isbn)
        {
            PageCount = pageCount;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"PageCount ={PageCount}");
        }
    }
    #endregion
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMangementModels
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }

        public Book(int bookId, string title, string author, bool isAvailable = true)
        {
            BookID = bookId;
            Title = title;
            Author = author;
            IsAvailable = isAvailable;
        }

        public override string ToString()
        {
            string status = IsAvailable ? " Available" : " Borrowed";
            return $"  [{BookID}] {Title} — {Author} | {status}";
        }


    }
}

using LibraryMangementDAL;
using LibraryMangementModels;

namespace LibraryMangementBLL
{
    public class BookBLL
    {
        private readonly BookDAL _bookDAL;

        public BookBLL()
        {
            _bookDAL = new BookDAL();
        }

        // Get All Books
        public List<Book> GetAllBooks()
        {
            return _bookDAL.GetAllBooks();
        }

        // Get Available Books 
        public List<Book> GetAvailableBooks()
        {
            return _bookDAL.GetAvailableBooks();
        }

        // Add Book
        public bool AddBook(string title, string author)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new Exception("Title cannot be empty.");

            if (string.IsNullOrWhiteSpace(author))
                throw new Exception("Author cannot be empty.");

            if (title.Length > 100)
                throw new Exception("Title is too long.");

            if (author.Length > 100)
                throw new Exception("Author is too long.");

            return _bookDAL.AddBook(title.Trim(), author.Trim());
        }

        // Delete Book
        public bool DeleteBook(int bookId)
        {
            if (bookId <= 0)
                throw new Exception("Invalid Book ID.");

            return _bookDAL.DeleteBook(bookId);
        }
    }
}
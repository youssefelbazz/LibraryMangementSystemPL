using LibraryMangementModels; // Import the Models namespace
using Microsoft.Data.SqlClient;
using System.Data;


namespace LibraryMangementDAL
{
    /// <summary>
    /// Handles data operations for the Books table.
    /// Uses ADO.NET with simple English comments.
    /// </summary>
    public class BookDAL
    {
        /// <summary>
        /// Get all books from the database.
        /// </summary>
        public List<Book> GetAllBooks()
        {
            var books = new List<Book>();

            using SqlConnection conn = DBHelper.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(
                "SELECT BookID, Title, Author, IsAvailable FROM Books", conn);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // Map data reader to Book model
                books.Add(new Book
                {
                    BookID = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Author = reader.GetString(2),
                    IsAvailable = reader.GetBoolean(3)
                });
            }

            return books;
        }

        /// <summary>
        /// Get only available books using the SQL View.
        /// </summary>
        public List<Book> GetAvailableBooks()
        {
            var books = new List<Book>();

            using SqlConnection conn = DBHelper.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(
                "SELECT BookID, Title, Author FROM AvailableBooks", conn);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // Map data reader to Book model
                books.Add(new Book
                {
                    BookID = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Author = reader.GetString(2)
                    // IsAvailable is always true in this view
                });
            }

            return books;
        }

        /// <summary>
        /// Add a new book to the database.
        /// </summary>
        public bool AddBook(string title, string author)
        {
            using SqlConnection conn = DBHelper.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Books (Title, Author) VALUES (@Title, @Author)", conn);

            // Use explicit SqlParameter for better type safety
            cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 100) { Value = title });
            cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 100) { Value = author });

            return cmd.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Delete a book by its ID.
        /// </summary>
        public bool DeleteBook(int bookId)
        {
            using SqlConnection conn = DBHelper.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(
                "DELETE FROM Books WHERE BookID = @BookID", conn);

            cmd.Parameters.Add(new SqlParameter("@BookID", SqlDbType.Int) { Value = bookId });

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
using LibraryMangementModels; // Import the Models namespace
using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryMangementDAL
{
    /// <summary>
    /// Handles data operations for the Borrows table.
    /// Uses ADO.NET with simple English comments.
    /// </summary>
    public class BorrowDAL
    {
        /// <summary>
        /// Borrow a book using the Stored Procedure.
        /// Returns success status and message.
        /// </summary>
        public (bool Success, string Message) BorrowBook(int bookId, int memberId)
        {
            try
            {
                using SqlConnection conn = DBHelper.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand("SP_BorrowBook", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                // Use explicit SqlParameter for better type safety
                cmd.Parameters.Add(new SqlParameter("@BookID", SqlDbType.Int) { Value = bookId });
                cmd.Parameters.Add(new SqlParameter("@MemberID", SqlDbType.Int) { Value = memberId });

                cmd.ExecuteNonQuery();

                return (true, "Book borrowed successfully.");
            }
            catch (SqlException ex)
            {
                // Return error message from database or trigger
                return (false, ex.Message);
            }
        }

        /// <summary>
        /// Return a book using the Stored Procedure.
        /// Returns success status and message.
        /// </summary>
        public (bool Success, string Message) ReturnBook(int borrowId)
        {
            try
            {
                using SqlConnection conn = DBHelper.GetConnection();
                conn.Open();

                using SqlCommand cmd = new SqlCommand("SP_ReturnBook", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@BorrowID", SqlDbType.Int) { Value = borrowId });

                cmd.ExecuteNonQuery();

                return (true, "Book returned successfully.");
            }
            catch (SqlException ex)
            {
                return (false, ex.Message);
            }
        }

        /// <summary>
        /// Get all active borrows (not returned yet) with book and member details.
        /// </summary>
        public List<Borrow> GetActiveBorrows()
        {
            var borrows = new List<Borrow>();

            using SqlConnection conn = DBHelper.GetConnection();
            conn.Open();

            string query = @"
                SELECT br.BorrowID, b.Title, m.FullName, br.BorrowDate
                FROM   Borrows br
                JOIN   Books   b ON br.BookID   = b.BookID
                JOIN   Members m ON br.MemberID = m.MemberID
                WHERE  br.ReturnDate IS NULL";

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                // Map data reader to Borrow model
                borrows.Add(new Borrow
                {
                    BorrowID = reader.GetInt32(0),
                    BookTitle = reader.GetString(1),      // Extra property for display
                    MemberName = reader.GetString(2),     // Extra property for display
                    BorrowDate = reader.GetDateTime(3)
                });
            }

            return borrows;
        }
    }
}
using LibraryMangementDAL;     
using LibraryMangementModels;


namespace LibraryMangementBLL
{
    /// <summary>
    /// Handles business logic for Borrow operations.
    /// Validates rules before calling the Data Access Layer.
    /// Uses simple English comments.
    /// </summary>
    public class BorrowBLL
    {
        private readonly BorrowDAL _borrowDAL;

        /// <summary>
        /// Constructor: Inject DAL dependency.
        /// </summary>
        public BorrowBLL()
        {
            _borrowDAL = new BorrowDAL();
        }

        /// <summary>
        /// Business logic to borrow a book.
        /// Validates input and rules before executing.
        /// </summary>
        public (bool Success, string Message) BorrowBook(int bookId, int memberId)
        {
            // Rule 1: Validate input IDs
            if (bookId <= 0 || memberId <= 0)
            {
                return (false, "Invalid Book ID or Member ID.");
            }

            // Rule 2: Check if member already borrowed this book and not returned yet
            // (Optional: Can be moved to DAL for better performance)
            var activeBorrows = _borrowDAL.GetActiveBorrows();
            bool alreadyBorrowed = activeBorrows.Exists(b =>
                b.BookID == bookId && b.MemberID == memberId);

            if (alreadyBorrowed)
            {
                return (false, "Member already has this book borrowed.");
            }

            // Rule 3: Call DAL to execute the borrow operation
            var result = _borrowDAL.BorrowBook(bookId, memberId);

            // Return result from DAL with optional business-level message
            if (result.Success)
            {
                return (true, $"Book #{bookId} borrowed by Member #{memberId}.");
            }

            return (false, result.Message);
        }

        /// <summary>
        /// Business logic to return a book.
        /// Validates borrow ID before executing.
        /// </summary>
        public (bool Success, string Message) ReturnBook(int borrowId)
        {
            // Rule 1: Validate borrow ID
            if (borrowId <= 0)
            {
                return (false, "Invalid Borrow ID.");
            }

            // Rule 2: Optional - Check if borrow record exists and is active
            // (Can query DAL here if needed for extra validation)

            // Rule 3: Call DAL to execute the return operation
            var result = _borrowDAL.ReturnBook(borrowId);

            if (result.Success)
            {
                return (true, $"Borrow #{borrowId} closed successfully.");
            }

            return (false, result.Message);
        }

        /// <summary>
        /// Get all active borrows with business-level filtering or sorting.
        /// </summary>
        public List<Borrow> GetActiveBorrows()
        {
            // Fetch data from DAL
            var borrows = _borrowDAL.GetActiveBorrows();

            // Business Rule: Sort by BorrowDate (newest first) for display
            return borrows.OrderByDescending(b => b.BorrowDate).ToList();
        }

        /// <summary>
        /// Get borrows by member ID with optional date range.
        /// Useful for member history view.
        /// </summary>
        public List<Borrow> GetBorrowsByMember(int memberId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Rule 1: Validate member ID
            if (memberId <= 0)
            {
                return new List<Borrow>(); // Return empty list for invalid input
            }

            // Fetch all active borrows (can be optimized by adding DAL method)
            var allBorrows = _borrowDAL.GetActiveBorrows();

            // Filter by member ID
            var filtered = allBorrows.Where(b => b.MemberID == memberId);

            // Filter by date range if provided
            if (fromDate.HasValue)
            {
                filtered = filtered.Where(b => b.BorrowDate >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                filtered = filtered.Where(b => b.BorrowDate <= toDate.Value);
            }

            return filtered.OrderByDescending(b => b.BorrowDate).ToList();
        }
    }
}
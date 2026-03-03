using LibraryMangementDAL;      
using LibraryMangementModels;


namespace LibraryMangementBLL
{
    /// <summary>
    /// Handles business logic for Borrow operations.
    /// Validates rules before calling the Data Access Layer.
    /// Uses simple English comments and OOP basics (No LINQ).
    /// </summary>
    public class BorrowBLL
    {
        private readonly BorrowDAL _borrowDAL;

        public BorrowBLL()
        {
            _borrowDAL = new BorrowDAL();
        }

        public (bool Success, string Message) BorrowBook(int bookId, int memberId)
        {
            
            if (bookId <= 0 || memberId <= 0)
            {
                return (false, "Invalid Book ID or Member ID.");
            }

       
            List<Borrow> activeBorrows = _borrowDAL.GetActiveBorrows();

            for (int i = 0; i < activeBorrows.Count; i++)
            {
                Borrow current = activeBorrows[i];

 
                if (current.BookID == bookId && current.MemberID == memberId)
                {
                    return (false, "Member already has this book borrowed.");
                }
            }

    
            var result = _borrowDAL.BorrowBook(bookId, memberId);


            if (result.Success)
            {
                return (true, "Book borrowed successfully.");
            }

            return (false, result.Message);
        }


        public (bool Success, string Message) ReturnBook(int borrowId)
        {
            if (borrowId <= 0)
            {
                return (false, "Invalid Borrow ID.");
            }

           
            var result = _borrowDAL.ReturnBook(borrowId);

            if (result.Success)
            {
                return (true, "Book returned successfully.");
            }

            return (false, result.Message);
        }

   
        public List<Borrow> GetActiveBorrows()
        {
          
            List<Borrow> borrows = _borrowDAL.GetActiveBorrows();

            for (int i = 0; i < borrows.Count - 1; i++)
            {
                for (int j = 0; j < borrows.Count - i - 1; j++)
                {
                    // Compare dates: if earlier date comes before later, swap them
                    if (borrows[j].BorrowDate < borrows[j + 1].BorrowDate)
                    {
                        Borrow temp = borrows[j];
                        borrows[j] = borrows[j + 1];
                        borrows[j + 1] = temp;
                    }
                }
            }

            return borrows;
        }

        public List<Borrow> GetBorrowsByMember(int memberId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            List<Borrow> result = new List<Borrow>();

            
            if (memberId <= 0)
            {
                return result; 
            }

            
            List<Borrow> allBorrows = _borrowDAL.GetActiveBorrows();

           
            for (int i = 0; i < allBorrows.Count; i++)
            {
                Borrow current = allBorrows[i];

             
                if (current.MemberID == memberId)
                {
                    bool include = true;

            
                    if (fromDate.HasValue && current.BorrowDate < fromDate.Value)
                    {
                        include = false;
                    }


                    if (include && toDate.HasValue && current.BorrowDate > toDate.Value)
                    {
                        include = false;
                    }

    
                    if (include)
                    {
                        result.Add(current);
                    }
                }
            }

        
            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = 0; j < result.Count - i - 1; j++)
                {
                    if (result[j].BorrowDate < result[j + 1].BorrowDate)
                    {
                        Borrow temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }

            return result;
        }
    }
}
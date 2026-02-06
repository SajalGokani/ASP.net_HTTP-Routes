namespace Library_Management_System.Controllers
{
    public class BorrowingController
    {
        public static string GetListOfBorrowedBooks()
        {
            return "Here is the list of borrowed books!";
        }

        //public static string GetReaderById(int id)
        //{
        //    return $"Here is book with id: {id}.";
        //}

        public static string BookBorrowed()
        {
            return "This book has been signed out!";
        }

        public static string DeleteBorrower()
        {
            return "The borrowed book has been returned";
        }
        public static string EditBorrowing()
        {
            return "The date the book has been borrowed has been extended";
        }
    }
}

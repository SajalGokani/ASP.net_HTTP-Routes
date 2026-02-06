namespace Library_Management_System.Controllers
{
    public class BookController
    {
        public static string GetAllBooks()
        {
            return "Here are all the books!";
        }

        //public static string GetBookById(int id)
        //{
        //    return $"Here is book with id: {id}.";
        //}

        public static string CreateBook()
        {
            return "New book added to library!";
        }

        public static string DeleteBook()
        {
            return "The book has been deleted from the library";
        }
        public static string EditBooks() 
        {
            return "The book information has been edited";
        }
    }
}

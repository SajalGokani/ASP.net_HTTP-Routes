namespace Library_Management_System.Controllers
{
    public class ReaderController
    {
        public static string GetReaders()
        {
            return "Here is the list of readers!";
        }

        //public static string GetReaderById(int id)
        //{
        //    return $"Here is book with id: {id}.";
        //}

        public static string AddReader()
        {
            return "New reader added!";
        }

        public static string DeleteReader()
        {
            return "Reader deleted";
        }
        public static string EditReader()
        {
            return "Reader's information was edited";
        }
    }
}

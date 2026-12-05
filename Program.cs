namespace C50_GSat_Basics05
{
    internal class Program
    {
        
        #region main class
            static void Main(string[] args)
        {
            Book book = new Book();
            Console.WriteLine(book.password);
        }
        #endregion

        #region question 1
        //Add a private string password = "secret"; field to a Book class. Try to print it from Main
        //(outside the class). What happens, and why?
        class Book
        {
            private string password = "secret";
        }
        //error
        //passowrd is private and unaccessible outside it's class
        #endregion
    }
    }


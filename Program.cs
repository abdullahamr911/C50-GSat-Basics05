namespace C50_GSat_Basics05
{
    internal class Program
    {
        
        #region main class
            static void Main(string[] args)
        {
            //Book book = new Book();
            //Console.WriteLine(book.password);
            //Book2 book2 = new Book2();
            //Console.WriteLine(book2.copiesInStock);
            //Book3 book3 = new Book3();
            //book3.Title = "java";
            //Console.WriteLine(book3.Title);
            book4 book4 = new book4();
            book4.genre = Genre.Science;
            Console.WriteLine(book4.genre);
        }
        #endregion

        #region enum
        public enum Genre : int
        {
            Science,
            NonFiction,
            Fiction,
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

        #region question 2
        //Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile?
        //Why?
        class Book2
        {
            internal int copiesInStock = 5;

        }
        //compiles
        //because internal is accessible
        #endregion

        #region question 3
        //Add a public string Title; field to Book.Set it and print it from Main.
        class Book3
        {
            public string Title;
        }

        #endregion

        //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
        //assign it Genre.Science, and print it.
        #region question 4
        class book4
        {
            public Genre genre;
        }
    
        #endregion
    }
}


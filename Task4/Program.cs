namespace Task4
{
    internal class Program
    {   
        
       enum Genre { Fiction, NonFiction, Science }
        class Book
        {
            private string password = "secret";
            internal int copiesInStock = 5;
            public string Title;
            public Genre BookGenre { get; set; }
        }
        static void Main(string[] args)
        {
            Book book = new Book();

            #region Q1
            /* Add a private string password = "secret"; field to a Book class.
               Try to print it from Main (outside the class). What happens, and why?
               Answer: compile-time error, because private members are accessible only inside the class. */
            // Console.WriteLine(book.password);
            #endregion

            #region Q2
            /* Add an internal int copiesInStock = 5; field to Book. Print it from Main.
               Does it compile?
               Answer: Yes, because internal members are accessible anywhere in the same project (assembly). */
            Console.WriteLine(book.copiesInStock);
            #endregion

            #region Q3
            /* Add a public string Title; field to Book. Set it and print it from Main. */
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
            #endregion

            #region Q4
            /* Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
               assign it Genre.Science, and print it. */
            book.BookGenre = Genre.Science;
            Console.WriteLine(book.BookGenre);
            #endregion

            #region Q5
            /* Print the underlying int value of Genre.Fiction, Genre.NonFiction,
               and Genre.Science by casting each to int. */
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            #endregion

            #region Q6
            /* Given int genreNumber = 1;, cast it into a Genre value and print the result. */
            int genreNumber = 1;
            Genre genreFromNumber = (Genre)genreNumber;
            Console.WriteLine(genreFromNumber);
            #endregion

            #region Q7
            /* Given Genre genre = Genre.Fiction;, convert it into a string using ToString()
               and print it. */
            Genre genre = Genre.Fiction;
            string genreName = genre.ToString();
            Console.WriteLine(genreName);
            #endregion

            #region Q8
            /* Given string genreText = "Science";, convert it into a Genre value
               using Enum.Parse() and print the result. */
            string scienceText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), scienceText);
            Console.WriteLine(parsedGenre);
            #endregion

            #region Q9
            /* Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse()
               to attempt the conversion. Print "Unknown genre" if it fails. */
            string mysteryText = "Mystery";
            Genre tryParsedGenre;
            if (!Enum.TryParse(mysteryText, out tryParsedGenre))
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion


        }
    }
}

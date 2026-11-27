
using System;

namespace A4
{
    class Book
    {
        private string password = "Secret";
        internal int copiesInStock = 5;
        public string Title;

        public Genre Genre { get; set; }
    }

    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    class Program
    {
        static void Main()
        {
            // Q1
            Book book1 = new Book();

            // Console.WriteLine(book1.password);
            // Compilation Error because password is private.


            // Q2
            Book book2 = new Book();

            Console.WriteLine(book2.copiesInStock);
            // Compiles successfully because internal members
            // can be accessed from any class in the same assembly.


            // Q3
            Book book3 = new Book();

            book3.Title = ".NET";

            Console.WriteLine(book3.Title);


            // Q4
            Book book4 = new Book();

            book4.Genre = Genre.Science;

            Console.WriteLine(book4.Genre);


            // Q5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);


            // Q6: Casting an integer to an enum returns the member with that underlying value.
            int genreNumber = 1;

            Genre genre1 = (Genre)genreNumber;

            Console.WriteLine(genre1);


            // Q7
            Genre genre2 = Genre.Fiction;

            Console.WriteLine(genre2.ToString());


            // Q8: Enum.Parse() converts a valid string into an enum value.
            string genreText1 = "Science";

            Genre genre3 = (Genre)Enum.Parse(typeof(Genre), genreText1);

            Console.WriteLine(genre3);


            // Q9: Enum.TryParse() attempts conversion without throwing an exception if it fails.
            string genreText2 = "Mystery";

            if (Enum.TryParse(genreText2, out Genre genre4))
            {
                Console.WriteLine(genre4);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
        }
    }
}

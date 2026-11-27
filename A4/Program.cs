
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
            // Compilation Error: password is private
            // and can only be accessed inside the Book class.


            // Q2
            Book book2 = new Book();

            Console.WriteLine(book2.copiesInStock);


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


            // Q6
            int genreNumber = 1;

            Genre genre1 = (Genre)genreNumber;

            Console.WriteLine(genre1);


            // Q7
            Genre genre2 = Genre.Fiction;

            Console.WriteLine(genre2.ToString());


            // Q8
            string genreText1 = "Science";

            Genre genre3 = (Genre)Enum.Parse(typeof(Genre), genreText1);

            Console.WriteLine(genre3);


            // Q9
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

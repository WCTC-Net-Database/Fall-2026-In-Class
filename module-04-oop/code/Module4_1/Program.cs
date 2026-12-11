namespace Module4_1
{
    public class Program
    {
        static void Main()
        {
            // List<int> numberList = new List<int>();

            Book book = new Book();
            book.Title = "Recursion";
            book.Author = "Blake Crouch";
            book.Pages = 329;
            book.Year = 2020;

            int x = 10;

            Console.WriteLine($"x: {x}");
            Console.WriteLine(book);

        }
    }

    public class Book
    {
        public string Title { get; set; } // auto-implemented property with default value
        public string Author { get; set; }
        public int Pages { get; set; }


        // Old Java-style "getter" and "setter" methods
        // public int GetYear()
        // {
        //     return year;
        // }

        // public void SetYear(int value)
        // {
        //     year = value;
        // }

        public int Year { get; set; } // auto-implemented property

        // public int Year
        // {
        //     get { return year; } // accessor
        //     set { year = value; } // mutator
        // }

        // public int DifficultyLevel
        // {
        //     get
        //     {
        //         if (Pages < 100)
        //         {
        //             return 1;
        //         }
        //         else if (Pages < 300)
        //         {
        //             return 2;
        //         }
        //         else
        //         {
        //             return 3;
        //         }
        //     }
        // }

        public override string ToString()
        {
            // Console.WriteLine($"{book.Title}, {book.Author} {book.Pages} pages");
            // Console.WriteLine($"Hours to read {book.Title}: {book.CalculateHoursToRead():F2}");
            // Console.WriteLine($"Year: {book.Year}");

            return $"{Title}, {Author} {Pages} pages";
        }

        public double CalculateHoursToRead()
        {
            // (pages * words per page / reading speed) / 60 min
            var baseTime = ((Pages * 250) / 250.0) / 60.0;
            return baseTime * DifficultyLevel();
        }

        private int DifficultyLevel()
        {
            if (Pages < 100)
            {
                return 1;
            }
            else if (Pages < 300)
            {
                return 2;
            }
            else
            {
                return 3;
            }
        }

    }
}

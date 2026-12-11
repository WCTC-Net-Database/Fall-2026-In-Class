namespace Module5_1
{
    public class Book
    {
        public string Title { get; set; } = "Unknown"; // auto-implemented property with default value
        public string Author { get; set; } = "Unknown";
        public string Publisher { get; set; } = "Unknown";
        public int Pages { get; init; }
        public int Year { get;  set; }

        
        // default constructor is automatically provided by the compiler if you don't define any constructors (initalizer)
        // public Book()

        public bool TrySetYear(int year)
        {
            if (year <= 0 || year > 9999)
            {
                return false;
            }
            Year = year;
            return true;
        }

        public override string ToString()
        {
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
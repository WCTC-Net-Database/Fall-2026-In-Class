namespace Module5_2
{
    public class Book
    {
        public string Title { get; set; } = "Unknown"; // auto-implemented property with default value
        public string Author { get; set; } = "Unknown";
        public string Publisher { get; set; } = "Unknown";
        public int Pages { get; init; }
        public int Year { get; set; }
        public bool IsCheckedOut {get;set;} = false;

        // TODO live (Section D): add  public bool IsCheckedOut { get; set; }


        // default constructor is automatically provided by the compiler if you don't define any constructors (initalizer)
        // abbreviation: ctor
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

        public void SetYear(int year)
        {

            // Inheritance: Object > Exception > SystemException > ArgumentException > ArgumentOutOfRangeException
            if (year <= 0 || year > 9999)
            {
                // throw new ArgumentOutOfRangeException(nameof(year), "Year must be between 0 and 9999");
                throw new ArgumentOutOfRangeException("Year must be between 0 and 9999", new FormatException(nameof(year)));

            }

            Year = year;
        }

        public override string ToString()
        {
            return $"{Title}, {Author}, {Year}, {Pages} pages";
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

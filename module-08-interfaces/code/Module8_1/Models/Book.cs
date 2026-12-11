namespace Module8_1
{
    public class Book
    {
        public string Title { get; set; } = "Unknown";
        public string Author { get; set; } = "Unknown";
        public string Publisher { get; set; } = "Unknown";
        public int Pages { get; init; }
        public int Year { get; set; }
        public bool IsCheckedOut { get; set; } = false;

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
            if (year <= 0 || year > 9999)
            {
                throw new ArgumentOutOfRangeException(nameof(year), "Year must be between 1 and 9999");
            }
            Year = year;
        }

        public override string ToString()
        {
            return $"{Title}, {Author}, {Year}, {Pages} pages";
        }

        public double CalculateHoursToRead()
        {
            var baseTime = ((Pages * 250) / 250.0) / 60.0;
            return baseTime * DifficultyLevel();
        }

        private int DifficultyLevel()
        {
            if (Pages < 100) return 1;
            if (Pages < 300) return 2;
            return 3;
        }
    }
}

namespace Module7_2
{
    public class FakeSqlBookRepository : IBookRepository
    {
        public void Save(List<Book> books)
        {
            Console.WriteLine("Pretending to save to a SQL database...");
        }
        public List<Book> Load()
        {
            Console.WriteLine("Pretending to load from a SQL database...");
            return new List<Book>()
            {
                new Book() { Title = "Fake SQL Book 1", Author = "Author 1", Pages = 100, Year = 2000 },
                new Book() { Title = "Fake SQL Book 2", Author = "Author 2", Pages = 200, Year = 2010 }
            };
        }
    }
}
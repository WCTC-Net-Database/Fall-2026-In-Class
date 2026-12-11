namespace Module8_1
{
    // Same interface as JsonBookRepository. Completely different body.
    // The point: whoever receives an IBookRepository does not know which
    // one they got. That decision lives at the top of the program.
    public class FakeSqlBookRepository : IBookRepository
    {
        public void Save(List<Book> books)
        {
            Console.WriteLine($"[SQL] Pretending to INSERT {books.Count} rows into Books table.");
        }

        public List<Book> Load()
        {
            Console.WriteLine("[SQL] Pretending to SELECT * FROM Books.");
            return new List<Book>()
            {
                new Book { Title = "Fake SQL Book 1", Author = "Author 1", Pages = 100, Year = 2000 },
                new Book { Title = "Fake SQL Book 2", Author = "Author 2", Pages = 200, Year = 2010 }
            };
        }
    }
}

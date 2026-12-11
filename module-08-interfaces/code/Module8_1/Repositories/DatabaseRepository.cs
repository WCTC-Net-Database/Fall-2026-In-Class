namespace Module8_1
{
    public class DatabaseRepository : IBookRepository
    {
        public DatabaseRepository(IDbContext dbContext)
        {
            dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            dbContext.Connect();
        }
        public void Save(List<Book> books)
        {
            dbContext.SaveBooks(books);
            Console.WriteLine($"[Database] Pretending to INSERT {books.Count} rows into Books table.");
        }

        public List<Book> Load()
        {
            var books = dbContext.LoadBooks();
            Console.WriteLine("[Database] Pretending to SELECT * FROM Books.");
            return books;
        }
    }
}

namespace Module8_1
{
    public class LibraryApp
    {
        private readonly IBookRepository _repo;

        public LibraryApp(IBookRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }
        
        public void Run()
        {
            Library library = new Library();
            library.Books.Add(new Book { Title = "Pre-Injection Demo", Author = "Mark", Pages = 100, Year = 2026 });
            _repo.Save(library.Books);

            var loaded = _repo.Load();
            Console.WriteLine($"Loaded {loaded.Count} books via the repository (Thursday pattern).");
            Console.WriteLine();
        }
    }
}

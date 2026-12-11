namespace Module8_1
{
    // LibraryApp does one thing: run the library workflow against WHATEVER
    // repository it was handed. It does not know, and does not care,
    // whether that repository saves to JSON, to SQL, to a file on the moon,
    // or to a fake that just prints. All it has is an IBookRepository.
    //
    // This is interface INJECTION. The dependency comes IN through the
    // constructor, instead of being created inside the class.
    public class LibraryApp
    {
        private readonly IBookRepository _repo;

        public LibraryApp(IBookRepository repo)
        {
            _repo = repo;
        }

        public void Run()
        {
            Library library = new Library();
            Console.WriteLine($"Library starts with {library.Books.Count} books.");

            library.Books.Add(new Book
            {
                Title = "Injected Demo",
                Author = "Mark",
                Pages = 100,
                Year = 2026
            });
            Console.WriteLine($"After adding one: {library.Books.Count} books.");

            _repo.Save(library.Books);

            List<Book> loaded = _repo.Load();
            Console.WriteLine($"Loaded {loaded.Count} books via the injected repository.");

            foreach (var book in loaded)
            {
                Console.WriteLine($"- {book.Title} by {book.Author}");
            }
        }
    }
}

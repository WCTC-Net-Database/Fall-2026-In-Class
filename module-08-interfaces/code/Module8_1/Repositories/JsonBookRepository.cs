namespace Module8_1
{
    // "is a" relationship: JsonBookRepository is an IBookRepository.
    // It honors the contract by saving and loading from a JSON file on disk.
    public class JsonBookRepository : IBookRepository
    {
        private readonly string _path = "Files/library.json";

        public void Save(List<Book> books)
        {
            JsonFileHelper.Save(books, _path);
        }

        public List<Book> Load()
        {
            return JsonFileHelper.Load<List<Book>>(_path) ?? new List<Book>();
        }
    }
}

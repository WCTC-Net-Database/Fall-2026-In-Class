namespace Module7_2
{
    // "is a" relationship: JsonBookRepository is a IBookRepository. It implements the contract defined by the interface.                     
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


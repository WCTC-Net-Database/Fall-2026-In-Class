namespace Module8_1
{
    public interface IBookRepository
    {
        void Save(List<Book> books);
        List<Book> Load();
    }
}

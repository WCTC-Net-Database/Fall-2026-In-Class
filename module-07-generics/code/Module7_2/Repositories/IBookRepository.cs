namespace Module7_2
{
    public interface IBookRepository
    {
        void Save(List<Book> books);
        List<Book> Load();

    }

#region commented-out code

    // public interface ILibrary
    // {
        
    //     List<Book> Books { get; set; }
        
    //     void CheckOutBook(string title);
    //     Book FindBook(string searchString);
    // }

    // public class CityLibrary : ILibrary {
        
    //     public void CheckOutBook(string title)
    //     {
    //         Book? foundBook = null;

    //         foreach (var book in Books)
    //         {
    //             if (String.Equals(book.Title, title, StringComparison.CurrentCultureIgnoreCase))
    //             {
    //                 foundBook = book;
    //                 Console.WriteLine($"Found book '{title}'");
    //                 break;
    //             }
    //         }

    //         if (foundBook == null)
    //         {
    //             throw new ArgumentException($"No book found with title '{title}'");
    //         }

    //         if (foundBook.IsCheckedOut)
    //         {
    //             throw new InvalidOperationException($"'{title}' is already checked out.");
    //         }

    //         Console.WriteLine($"Book checked out: '{title}'");
    //         foundBook.IsCheckedOut = true;
    //     }
    // }
#endregion
}


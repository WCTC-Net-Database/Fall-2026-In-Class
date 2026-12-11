namespace Module5_2
{
    public class Library
    {
        public List<Book> Books { get; set; } = new List<Book>()
        {
            new Book() { Title = "Recursion", Author = "Blake Crouch", Pages = 329, Year = 2020 },
            new Book() { Title = "Dark Matter", Author = "Blake Crouch", Pages = 342, Year = 2016 },
            new Book() { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Pages = 180, Year = 1925 },
            new Book() { Title = "To Kill a Mockingbird", Author = "Harper Lee", Pages = 281, Year = 1960 },
            new Book() { Title = "1984", Author = "George Orwell", Pages = 328, Year = 1949 },
            new Book() { Title = "Pride and Prejudice", Author = "Jane Austen", Pages = 279, Year = 1813 },
            new Book() { Title = "The Catcher in the Rye", Author = "J.D. Salinger", Pages = 214, Year = 1951 },
            new Book() { Title = "The Hobbit", Author = "J.R.R. Tolkien", Pages = 310, Year = 1937 },
            new Book() { Title = "Fahrenheit 451", Author = "Ray Bradbury", Pages = 194, Year = 1953 },
            new Book() { Title = "Project Hail Mary", Author = "Andy Weir", Pages = 476, Year = 2021 },
            new Book() { Title = "The Martian", Author = "Andy Weir", Pages = 369, Year = 2011 },
            new Book() { Title = "Brave New World", Author = "Aldous Huxley", Pages = 311, Year = 1932 },
            new Book() { Title = "The Lord of the Rings", Author = "J.R.R. Tolkien", Pages = 1178, Year = 1954 },
            new Book() { Title = "Frankenstein", Author = "Mary Shelley", Pages = 280, Year = 1818 },
            new Book() { Title = "Animal Farm", Author = "George Orwell", Pages = 112, Year = 1945 },
            new Book() { Title = "Dune", Author = "Frank Herbert", Pages = 412, Year = 1965 },
            new Book() { Title = "The Road", Author = "Cormac McCarthy", Pages = 287, Year = 2006 },
            new Book() { Title = "Ender's Game", Author = "Orson Scott Card", Pages = 324, Year = 1985 },
            new Book() { Title = "Jane Eyre", Author = "Charlotte Brontë", Pages = 507, Year = 1847 }
        };

        public void CheckOutBook(string title)
        {
            Book? foundBook = null;

            // Search for book
            foreach (var book in Books)
            {
                if (String.Equals(book.Title, title, StringComparison.CurrentCultureIgnoreCase))
                {
                    foundBook = book;
                    Console.WriteLine($"Found book '{title}'");
                    break;
                }
            }

            if (foundBook == null)
            {
                throw new ArgumentException($"No book found with title '{title}'");
            }

            if (foundBook.IsCheckedOut)
            {
                throw new InvalidOperationException($"'{title}' is already checked out.");
            }

            Console.WriteLine($"Book checked out: '{title}");
            foundBook.IsCheckedOut = true;

        }

        public Book FindBook(string searchString)
        {
            foreach (var book in Books)
            {
                if (book.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    book.Author.Contains(searchString, StringComparison.OrdinalIgnoreCase) )
                {
                    return book;
                }
            }

            var newBook = new Book() { Title = "Not Found", Author = "N/A", Pages = 0 };
            newBook.TrySetYear(0);
            return newBook;
        }

        // TODO live (Section D): add CheckOut method that throws for program-rule violations.
        //
        //   public void CheckOut(string title)
        //   {
        //       Book? found = null;
        //       foreach (var b in Books)
        //       {
        //           if (b.Title == title)
        //           {
        //               found = b;
        //               break;
        //           }
        //       }
        //
        //       if (found == null)
        //       {
        //           throw new ArgumentException($"No book titled '{title}' in the library");
        //       }
        //
        //       if (found.IsCheckedOut)
        //       {
        //           throw new InvalidOperationException(
        //               $"'{title}' is already checked out"
        //           );
        //       }
        //
        //       found.IsCheckedOut = true;
        //   }
    };
}

namespace Module5_2
{
    public class Program
    {
        static void Main()
        {
            // =============================================================================
            // Module 5 — Day 2: Throwing and Catching Exceptions
            // Topic: When "return false" isn't enough. Rule violations become exceptions.
            //
            // Four sections:
            //   SECTION A — Recap: Day 1's validated Book with TrySetYear
            //   SECTION B — Throw instead of return — ArgumentOutOfRangeException  (bridge to M5P3)
            //   SECTION C — Catch at the call site with try/catch
            //   SECTION D — Program-rule violations — InvalidOperationException     (bridge to M5P3)
            // =============================================================================


            // -----------------------------------------------------------------------------
            // SECTION A — Recap: Day 1's Book (init Pages, TrySetYear, Validate helpers)
            //
            // Hard-coded demo — no interactive prompts needed to see Tuesday's work pay off.
            // TrySetYear returns a bool; we check it and branch.
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section A: Recap ===");

            Book book = new Book { Title = "Recursion", Author = "Blake Crouch", Pages = 329 };

            if (book.TrySetYear(2020))
            {
                Console.WriteLine($"Year accepted: {book}, ({book.Year})");
            }

            if (!book.TrySetYear(10000))
            {
                Console.WriteLine("Rejected year 10000 (TrySetYear returned false)");
            }

            Console.WriteLine();


            // -----------------------------------------------------------------------------
            // SECTION B — Throw instead of return  (bridge to M5P3)
            //
            // Question for the class: "TrySetYear returns false. But what if the caller
            // ignores the return value and just assumes it worked?"
            //
            // Sometimes "return false" is too polite. When a rule is violated, we want
            // the program to STOP, not keep running with silently-broken data.
            // That's what exceptions are for.
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section B: Throwing an exception ===");

            Book book1 = new Book { Title = "Recursion", Author = "Blake Crouch", Pages = 329 };
            book1.SetYear(2000);
            Console.WriteLine(book1);


            // -----------------------------------------------------------------------------
            // SECTION C — Catch it at the call site
            //
            // try/catch is the matching other half of throw. The try block runs the
            // risky code; if any throw fires inside it, control jumps to the catch.
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section C: try/catch ===");

            try
            {
                book1.SetYear(10000);
                Console.WriteLine(book1);
            }
            // Inheritance: Object > Exception > SystemException > ArgumentException > ArgumentOutOfRangeException
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"An ArgumentOutOfRangeException error occurred."); // Simulate logging to a support log
                Console.WriteLine($"Reason: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                Console.WriteLine($"Source: {ex.Source}");
                Console.WriteLine($"Param: {ex.ParamName}");
                Console.WriteLine($"Inner: {ex.InnerException}");
                Console.WriteLine($"Message: {ex.InnerException?.Message}");
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"An ArgumentException error occurred."); // Simulate logging to a support log
            }
            catch (FormatException)
            {
                Console.WriteLine($"An ArgumentOutOfRangeException error occurred."); // Simulate logging to a support log
            }
            catch (Exception)
            {
                Console.WriteLine($"An Exception error occurred."); // Simulate logging to a support log                
            }
            // finally
            // {
            //     Console.WriteLine("Finally we are done");
            // }

            Console.WriteLine();


            // -----------------------------------------------------------------------------
            // SECTION D — Program-rule violations  (bridge to M5P3)
            //
            // Not all errors are "bad input." Some are "bad state." Example: checking
            // out a book that's already checked out. The INPUT is fine (title spelled
            // correctly, book exists). The OPERATION is invalid for current state.
            // That's InvalidOperationException.
            // -----------------------------------------------------------------------------
            Console.WriteLine("=== Section D: InvalidOperationException ===");

            Library library = new Library();
            
            var title = "Dark Matter";
            // try to check out a book
            try
            {
                library.CheckOutBook(title);
                library.CheckOutBook(title);
            }
            catch (ArgumentException ex)
            {
                System.Console.WriteLine($"Failed to check out book '{title}'");
                System.Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                System.Console.WriteLine($"Unable to check out book '{title}'");
                System.Console.WriteLine(ex.Message);
            }

        }
    }
}

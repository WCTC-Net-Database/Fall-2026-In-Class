namespace Module6_1
{
    public class Validate
    {
        // Validate.AskForString(ref author, "Enter Author: ", "Author cannot be empty.");
        public static void AskForString(ref string input, string prompt, string errorMessage)
        {
            bool isValid = false;

            do
            {
                Console.Write(prompt);
                input = Console.ReadLine() ?? "";
                isValid = !string.IsNullOrWhiteSpace(input);

                if (isValid)
                {
                    Console.WriteLine($"You entered: {input}");
                    break;
                }

                Console.WriteLine(errorMessage);
            }
            while (!isValid);
        }

        // pass by value example
        public static int PassValue(int value)
        {
            value = 100;
            return value;
        }

        // pass by reference example
        public static void PassReference(ref int value)
        {
            value = 100;
        }
    }
}

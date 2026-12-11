namespace Module5_1
{
    public class Validate
    {

        // Validate.AskForString(ref author, "Enter Author: ", "Author cannot be empty. Please enter a valid author.");

        public static void AskForString(ref string input, string prompt, string errorMessage)
        {
            bool isValid = false;

            do
            {
                Console.Write(prompt);
                input = Console.ReadLine();
                isValid = !string.IsNullOrWhiteSpace(input);

                if (isValid)
                {
                    Console.WriteLine($"You entered: {input}");
                    break; // exit the loop if the input is valid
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
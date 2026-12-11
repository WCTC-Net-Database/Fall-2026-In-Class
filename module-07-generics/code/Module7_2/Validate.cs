namespace Module7_2
{
    public class Validate
    {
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

        public static int PassValue(int value)
        {
            value = 100;
            return value;
        }

        public static void PassReference(ref int value)
        {
            value = 100;
        }
    }
}

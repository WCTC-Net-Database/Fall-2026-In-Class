namespace Module1_2
{
    // defines scope of the program
    public class Program
    {
        public static void Main(string[] args)
        {
            string myString = "Hello, World!";
            Car myCar = new Car();
            
            bool isValid = false;
            int result = 0;
            do
            {
                Console.Write("Please enter a number> ");
                string? input = Console.ReadLine();

                isValid = int.TryParse(input, out result);
            }
            while (!isValid);

            Console.WriteLine($"You entered {result}.");
        }

        public class Car
        {
            public int speed = 0;

            public void Start()
            {
                Console.WriteLine("Car is starting...");
            }
        }
    }


}
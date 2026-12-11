string[] weekdays = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

List<int> moodRatings = new List<int>();

for (int index = 0; index < weekdays.Length; index++)
{
    Console.Write($"Enter your mood rating for {weekdays[index]} (1 = low, 5 = great): ");
    int rating = int.Parse(Console.ReadLine());

    while (rating < 1 || rating > 5)
    {
        Console.Write("Rating must be between 1 and 5. Please enter a valid rating: ");
        rating = int.Parse(Console.ReadLine());
    }

    moodRatings.Add(rating);
}

int total = 0;

Console.WriteLine("\nMood ratings:");
for (int index = 0; index < moodRatings.Count; index++)
{
    Console.WriteLine($"{weekdays[index]}: {moodRatings[index]}");
    total += moodRatings[index];
}

double average = (double)total / moodRatings.Count;
Console.WriteLine($"Average mood rating: {average:F1}");

if (average >= 4)
{
    Console.WriteLine("You had a great week overall!");
}
else if (average >= 3)
{
    Console.WriteLine("Your week was somewhere in the middle.");
}
else
{
    Console.WriteLine("It sounds like you had a difficult week.");
}
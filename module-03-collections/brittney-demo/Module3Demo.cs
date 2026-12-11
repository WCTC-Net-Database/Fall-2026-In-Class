int score1 = 88, score2 = 94, score3 = 100;
int[] numbers = new int[30];

numbers[0] = score1;
numbers[1] = score2;
numbers[2] = score3;
numbers[3] = 79;
// Console.WriteLine(numbers[0]);

// Use a loop to iterate over a collection
// The loop control variable 'i' can be used as an index as well
// You can hard code the size or dynamically find it with .Length
// Do not include the size as a valid index
for (int i = 0; i < numbers.Length; i++)
{
    // I want to skip the elements with zero
    // continue will abruptly leave the current iteration
    if (numbers[i] == 0)
        continue;
    
    Console.WriteLine(numbers[i]);
}

// You cannot update the .Length property after the array is created
// It is read-only
// numbers.Length = 50;

// Using a variable total as an accumulator (to sum up values)
// int total = 0;
// foreach (int score in numbers)
// {
//     total += score;
// }
//
// Console.WriteLine($"Total values: {total}");

// We can use built-in methods instead
Console.WriteLine($"Total values: {numbers.Sum()}");

Array.Sort(numbers);

// If you don't want to loop, you can join the data together into a string
Console.WriteLine(string.Join(", ", numbers));

int[] array1 = [5, 3, 1, 2, 4];
int[] array2 = new int[5];

Array.Sort(array1);
Array.Copy(array1, array2, array1.Length);

bool theSame = array1.SequenceEqual(array2);
int total = array1.Sum();
double avg = array1.Average();
int min = array1.Min();
int max = array1.Max();

Console.WriteLine($"""
                  Array 1: {string.Join(", ", array1)}
                  Array 2: {string.Join(", ", array2)}
                  The same: {theSame}
                  Total: {total}
                  Average: {avg}
                  Min: {min}
                  Max: {max}
                  """);
                  
string[] weekdays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"];
int[] hoursWorked = [8, 6, 9, 10, 4];

Array.Sort(hoursWorked, weekdays);

Console.WriteLine(string.Join(", ", hoursWorked));
Console.WriteLine(string.Join(", ", weekdays));
Console.WriteLine("Most work: " + weekdays[^1]);
Console.WriteLine("Least work: " + weekdays[0]);

List<double> prices = [10.99, 12.5, 2.85, 5.25];

prices.Add(15.99);
prices.Insert(0, 2.12);
prices.Add(12.5);
prices.Remove(12.5);

foreach (var price in prices)
{
    Console.WriteLine(price);
}

// Manual loop for string.Join(", ", prices)
for (int i = 0; i < prices.Count; i++)
{
    Console.Write($"{prices[i]:P}"); // string interpolation with format specifier for currency
    
    if (i < prices.Count - 1)
        Console.Write(", ");
}

Console.WriteLine();

// If you print your object, it just prints its type (not the data within)
// Console.WriteLine(hoursWorked);
// Console.WriteLine(prices);

Dictionary<string, int> hoursPerDay = new()
{
    ["Monday"] = 8,
    ["Tuesday"] = 6,
    ["Wednesday"] = 9,
    ["Thursday"] = 10,
    ["Friday"] = 4
};

var scores = new Dictionary<string, int>();
// Adds a new record, breaks if key already exists
// Check if the key exists first before adding to prevent error
if (!scores.Keys.Contains("Monday"))
{
    scores.Add("Monday", 10);
}

// Add a new record or update exsiting
scores["Tuesday"] = 50;

hoursPerDay["Friday"] = 10;
Console.WriteLine(hoursPerDay["Friday"]);

foreach (KeyValuePair<string, int> day in hoursPerDay)
{
    Console.WriteLine($"{day.Key}: {day.Value}");
}

Console.WriteLine("Weekly Work Hours Tracker");
Console.WriteLine("-------------------------");

// ==================================================
// ARRAYS
// Fixed-size collection
// ==================================================

// Implicit size: we initialize with 5 elements, so that is the size
int[] dailyHours = [8, 6, 9, 10, 4];

Console.WriteLine("\nDaily Hours:");

foreach (int hours in dailyHours)
{
    Console.WriteLine(hours);
}


// Access an item by index
Console.WriteLine($"\nFirst day's hours: {dailyHours[0]}");

// Modify an item
dailyHours[4] = 5;

Console.WriteLine($"Updated Friday hours: {dailyHours[^1]}");

// Process array data with an accumulator (sum)
int totalHours = 0;

foreach (int hours in dailyHours)
{
    totalHours += hours;
}

double averageHours = (double)totalHours / dailyHours.Length;

// use built-in methods instead
// totalHours = dailyHours.Sum();
// averageHours = dailyHours.Average();

Console.WriteLine($"Total hours: {totalHours}");
Console.WriteLine($"Average hours: {averageHours:F1}");


// ==================================================
// LISTS
// Dynamic collection
// ==================================================

List<string> tasks =
[
    "Grade assignments",
    "Prepare lecture",
    "Answer emails"
];

Console.WriteLine("\nTasks:");

foreach (string task in tasks)
{
    Console.WriteLine(task);
}


// Add an item
tasks.Add("Take attendance");

// Modify an item
tasks[1] = "Prepare Module 3 lecture";

// Remove an item
tasks.Remove("Answer emails");

Console.WriteLine("\nUpdated Tasks:");

// Use for loop instead of foreach to capture the index (order)
for (int i = 0; i < tasks.Count; i++)
{
    Console.WriteLine($"{i + 1}. {tasks[i]}");
}


// Search the list
Console.Write("\nEnter a task to search for: ");
string searchTask = (Console.ReadLine() ?? "").Trim();

if (tasks.Contains(searchTask))
{
    Console.WriteLine("Task found.");
}
else
{
    Console.WriteLine("Task not found.");
}

// Simplify with a conditional
// Console.WriteLine(tasks.Contains(Console.ReadLine() ?? "") ? "Task found" : "Task not found");


// ==================================================
// DICTIONARIES
// Key/value collection
// ==================================================

Dictionary<string, int> hoursPerDay = new()
{
    ["Monday"] = 8,
    ["Tuesday"] = 6,
    ["Wednesday"] = 9,
    ["Thursday"] = 10,
    ["Friday"] = 4
};

Console.WriteLine("\nHours Per Day:");

foreach (KeyValuePair<string, int> entry in hoursPerDay)
{
    Console.WriteLine($"{entry.Key}: {entry.Value} hours");
}

// Remember: this prints the collection type, not the contents
// Console.WriteLine(hoursPerDay);

// Access a value by key
Console.WriteLine($"\nMonday hours: {hoursPerDay["Monday"]}");

// Modify a value
hoursPerDay["Friday"] = 10;

// Add a new key/value pair
hoursPerDay["Saturday"] = 0;

Console.WriteLine("\nUpdated Hours:");

foreach (KeyValuePair<string, int> entry in hoursPerDay)
{
    Console.WriteLine($"{entry.Key}: {entry.Value} hours");
}


// Search for a key
Console.Write("\nEnter a day to search for: ");
string searchDay = Console.ReadLine() ?? "";

if (hoursPerDay.ContainsKey(searchDay))
{
    Console.WriteLine($"{searchDay}: {hoursPerDay[searchDay]} hours");
}
else
{
    Console.WriteLine("Day not found.");
}


// ==================================================
// SUMMARY
// ==================================================

Console.WriteLine("\nCollection Summary");
Console.WriteLine("------------------");
Console.WriteLine($"Array items: {dailyHours.Length}");
Console.WriteLine($"List items: {tasks.Count}");
Console.WriteLine($"Dictionary entries: {hoursPerDay.Count}");
// =============================================================================
// Module 3 — Tuesday night live demo
// Topic: Collections beyond arrays and lists
//
// We'll walk this file top to bottom. Six sections:
//   SECTION A — recap: array and List (where we already are)
//   SECTION B — Dictionary: access by name, not position
//   SECTION C — HashSet: only unique values
//   SECTION D — Queue: first in, first out (FIFO)
//   SECTION E — Stack: last in, first out (LIFO) — the "undo" shape
//
// =============================================================================


// -----------------------------------------------------------------------------
// SECTION A — Recap: array and List
// -----------------------------------------------------------------------------
Console.WriteLine("=== Section A: Array and List (recap) ===");

var arrayStrings = new string[8];
arrayStrings[0] = "apple";
arrayStrings[1] = "banana";
arrayStrings[2] = "cherry";
arrayStrings[5] = "date";


// int[] arrayNumbers = new int[] { 1, 2, 3 };
// string[] arrayEmpty = new string[0];
// double[] arrayDoubles = new double[5]; // 0.0, 0.0, 0.0, 0.0, 0.0

arrayStrings[1] = default;

for (int i = 0; i < arrayStrings.Length; i++)
{
    if (arrayStrings[i] == default)
    {
        continue;
    }
    Console.WriteLine($"arrayStrings[{i}] = {arrayStrings[i]}");
}

List<string> listStrings = new List<string>();
listStrings.Add("apple");
listStrings.Add("banana");
listStrings.Add("cherry");
listStrings.Add("banana");

listStrings.Remove("banana");

foreach (string str in listStrings)
{
    Console.WriteLine($"My list has: {str}");
}

Console.WriteLine();

// -----------------------------------------------------------------------------
// SECTION B — Dictionary: look up by name, not by position
//
// Question for the class: "If you wanted to look up the price of a burger
// on a menu, would you want to remember what POSITION it's at?"
// No — you'd want to ask for it by name. That's a Dictionary.
// -----------------------------------------------------------------------------
Console.WriteLine("=== Section B: Dictionary ===");

// string[] weekdays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"];
// int[] hoursWorked = [8, 6, 9, 10, 4];
// Console.WriteLine("Least work: " + weekdays[0]); weekdays["Tuesday"]]

Dictionary<string, int> menu = new Dictionary<string, int>();
menu["burger"] = 5;
menu["fries"] = 2;
menu["soda"] = 1;

Console.WriteLine($"A burger costs {menu["burger"]:C}");

if (menu.ContainsKey("pizza"))
{
    Console.WriteLine($"A pizza costs {menu["pizza"]:C}");
}
else
{
    Console.WriteLine("Sorry, we don't have pizza.");
}

foreach (KeyValuePair<string, int> item in menu)
{
    Console.WriteLine($"Menu item: {item.Key}, price: {item.Value:C}");
}
Console.WriteLine();

// -----------------------------------------------------------------------------
// SECTION C — HashSet: only unique values
//
// Question for the class: "A website wants to know how many DIFFERENT
// people visited today, not how many visits total. How do we do that?"
// A HashSet silently refuses duplicates — you can add 'alice' ten times
// and the set still just has 'alice' once.
// -----------------------------------------------------------------------------
Console.WriteLine("=== Section C: HashSet ===");
HashSet<string> uniqueFoods = new HashSet<string>();
uniqueFoods.Add("apple");
uniqueFoods.Add("banana");
uniqueFoods.Add("cherry");
uniqueFoods.Add("banana");

foreach (string str in uniqueFoods)
{
    Console.WriteLine($"My unique foods has: {str}");
}
Console.WriteLine();

// -----------------------------------------------------------------------------
// SECTION D — Queue: first in, first out (FIFO)
//
// Question for the class: "You walk into a coffee shop. Who gets served
// next — the person who just walked in, or the person who's been in line
// the longest?" That's a Queue.
//
// Add with Enqueue, remove with Dequeue. You don't use an index — the
// collection decides who's next based on the order you added them.
// -----------------------------------------------------------------------------
Console.WriteLine("=== Section D: Queue ===");
Queue<string> line = new Queue<string>();
line.Enqueue("Alice");
line.Enqueue("Bob");
line.Enqueue("Charlie");

while (line.Count > 0)
{
    Console.WriteLine($"Number of people in line: {line.Count}");

    var nextPerson = line.Peek(); // look at the next person without removing them
    Console.WriteLine($"Peeking at next person in line: {nextPerson}");
    Console.WriteLine($"Serving: {line.Dequeue()}");
    Console.WriteLine();
}

// -----------------------------------------------------------------------------
// SECTION E — Stack: last in, first out (LIFO)
//
// Question for the class: "You hit Ctrl+Z. What gets undone — the first
// thing you did today, or the MOST RECENT thing?" Most recent. That's a
// Stack.
//
// Add with Push, remove with Pop. Same shape as Queue but the OTHER end.
// Peek lets you look at the top without removing it.
// -----------------------------------------------------------------------------
Console.WriteLine("=== Section E: Stack ===");

Stack<string> plateStack = new Stack<string>();
plateStack.Push("bottom plate");
plateStack.Push("middle plate");
plateStack.Push("top plate");

while (plateStack.Count > 0)
{
    Console.WriteLine($"Number of plates in stack: {plateStack.Count}");

    var nextPlate = plateStack.Peek(); // look at the next plate without removing it
    Console.WriteLine($"Peeking at next plate in stack: {nextPlate}");
    Console.WriteLine($"Removing: {plateStack.Pop()}");
    Console.WriteLine();
}
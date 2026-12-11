/*
 * Module 1 Phase 1 - Movie Night Budget
 * Brittney Schultz
 * 08/26/2026
 */

Console.WriteLine("Movie Night Budget");
Console.WriteLine("------------------");

Console.Write("Enter the ticket price: ");
decimal ticketPrice = decimal.Parse(Console.ReadLine() ?? "0");

Console.Write("Enter the number of tickets: ");
int numberOfTickets = int.Parse(Console.ReadLine() ?? "0");

Console.Write("Enter the snack cost: ");
decimal snackCost = decimal.Parse(Console.ReadLine() ?? "0");

decimal ticketTotal = ticketPrice * numberOfTickets;
decimal totalCost = ticketTotal + snackCost;

Console.WriteLine();
Console.WriteLine($"Ticket total: {ticketTotal:C}");
Console.WriteLine($"Snack cost: {snackCost:C}");
Console.WriteLine($"Total movie night cost: {totalCost:C}");
# Module 1 Phase 1

## Step 1

Theme: Movie night budget

Inputs: ticket price, number of tickets, snack cost

Operations: multiplication, addition

Output: total amount spent

I think the movie night budget will be fun because I'm going to a movie this weekend!

## Step 2

During testing, the code was more advanced and I had to ask it to simplify.

## Step 3
### Test cases

- Normal case
  - Inputs: ticket price = 12.50, tickets = 3, snack cost = 8.75
  - Calculation: 12.50 × 3 = 37.50; 37.50 + 8.75 = 46.25
  - Expected output: ticket total = $37.50, snack cost = $8.75, total = $46.25
  - Actual output: $46.25
  - Test passed: Yes
- Mixed case
  - Inputs: ticket price = 9.00, tickets = 2, snack cost = 14.50
  - Calculation: 9.00 × 2 = 18.00; 18.00 + 14.50 = 32.50
  - Expected output: ticket total = $18.00, snack cost = $14.50, total = $32.50
  - Actual output: $32.50
  - Test passed: Yes
- Edge case
  - Inputs: ticket price = 10.00, tickets = 0, snack cost = 0.00
  - Calculation: 10.00 × 0 = 0.00; 0.00 + 0.00 = 0.00
  - Expected output: ticket total = $0.00, snack cost = $0.00, total = $0.00
  - Actual output: $0.00
  - Test passed: Yes

## Step 4
I added a comment header for program.cs

Main syntax and logic takeaways:
- Variables store user input
- Console.ReadLine() reads text from the user
- Parse converts text to numbers
- Multiplication uses 
- Addition uses +
- $"" string interpolation lets you format output nicely
- {ticketTotal:C} formats numbers as currency
- Order of operations matters: compute ticketTotal before adding snack cost
- Simple logic: total = ticket price × number of tickets + snack cost
